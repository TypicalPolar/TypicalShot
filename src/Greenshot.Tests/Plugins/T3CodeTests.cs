/*
 * Greenshot - a free and open source screenshot tool
 * Copyright (C) 2007-2026 Thomas Braun, Jens Klingen, Robin Krom, Francis Noel
 * 
 * For more information see: https://getgreenshot.org/
 * The Greenshot project is hosted on GitHub https://github.com/greenshot/greenshot
 * 
 * This program is free software: you can redistribute it and/or modify
 * it under the terms of the GNU General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 * 
 * This program is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU General Public License for more details.
 * 
 * You should have received a copy of the GNU General Public License
 * along with this program.  If not, see <https://www.gnu.org/licenses/>.
 */

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Dapplo.Windows.Common.Structs;
using Dapplo.Windows.Input.Enums;
using Greenshot.Base.Core;
using Greenshot.Base.Core.Enums;
using Greenshot.Base.Interfaces;
using Greenshot.Base.Interfaces.Ocr;
using Greenshot.Base.Interfaces.Plugin;
using Greenshot.Base.Threading;
using Greenshot.Plugin.T3Code;
using Greenshot.Plugin.T3Code.Api;
using Greenshot.Plugin.T3Code.ViewModels;
using Greenshot.Plugin.T3Code.Views;
using Xunit;

namespace Greenshot.Tests.Plugins
{
    public class T3CodeTests
    {
        private const string Snapshot = @"{
          ""projects"": [
            { ""id"": ""p1"", ""title"": ""Quiet"", ""workspaceRoot"": ""C:\\Quiet"", ""archivedAt"": null },
            { ""id"": ""p2"", ""title"": ""Busy"", ""workspaceRoot"": ""C:\\Busy"" },
            { ""id"": ""p3"", ""title"": ""Old"", ""workspaceRoot"": ""C:\\Old"", ""archivedAt"": ""2026-01-01T00:00:00Z"" } ],
          ""threads"": [
            { ""id"": ""t1"", ""projectId"": ""p1"", ""title"": ""Fix the login"", ""status"": ""completed"", ""updatedAt"": ""2026-12-01T10:00:00Z"" },
            { ""id"": ""t2"", ""projectId"": ""p2"", ""title"": ""Older"", ""status"": ""completed"", ""updatedAt"": ""2026-12-26T10:00:00Z"", ""latestUserMessageAt"": ""2026-12-02T10:00:00Z"" },
            { ""id"": ""t3"", ""projectId"": ""p2"", ""title"": ""Editor gap"", ""status"": ""running"", ""latestUserMessageAt"": ""2026-12-27T10:00:00Z"" },
            { ""id"": ""t4"", ""projectId"": ""p2"", ""title"": ""Done"", ""status"": ""completed"", ""settledAt"": ""2026-12-20T10:00:00Z"", ""updatedAt"": ""2026-12-20T10:00:00Z"" },
            { ""id"": ""t5"", ""projectId"": ""p2"", ""title"": ""Archived"", ""archivedAt"": ""2026-12-20T10:00:00Z"" },
            { ""id"": ""t6"", ""projectId"": ""p2"", ""title"": ""Helper"", ""lineage"": { ""relationshipToParent"": ""subagent"" } },
            { ""id"": ""t7"", ""projectId"": ""p3"", ""title"": ""In an archived project"" } ] }";

        public T3CodeTests() => TestEnvironment.EnsureInitialized();

        private static T3SendViewModel NewViewModel(IT3CodeConfiguration configuration, string text = null) =>
            new T3SendViewModel(text, _ => Task.FromResult(new T3TargetList(T3Target.Parse(Snapshot, "env"))), configuration,
                text == null ? null : "RapidOcr would read this more accurately. Switch on the plugin RapidOcr on the Plugins tab of the settings.");

        [Fact]
        public void Parse_ProjectsAndThreads_LatestFirst_ANewThreadPerProject()
        {
            var targets = T3Target.Parse(Snapshot, "env");
            Assert.Equal(new[] { "project:p2", "t3", "t4", "t2", "project:p1", "t1" }, targets.Select(target => target.Key));
            Assert.True(targets[2].IsSettled);
            Assert.Equal(@"C:\Busy", targets[0].Project.WorkspaceRoot);
            Assert.Null(targets[0].Link);
            Assert.Equal("t3code://threads/env/t3", targets[1].Link);
        }

        [Fact]
        public void Parse_AnotherComputer_NoNewThreadInAProjectWithoutThreads()
        {
            const string json = @"{ ""projects"": [ { ""id"": ""p1"", ""title"": ""Empty"" } ], ""threads"": [] }";
            Assert.Empty(T3Target.Parse(json, "remote", "Workshop"));
            Assert.Null(Assert.Single(T3Target.Parse(json, "env")).StartFrom);
        }

        [Theory]
        [InlineData(null, "Control,Shift,KeyN")]
        [InlineData("not json", "Control,Shift,KeyN")]
        [InlineData(@"[{""key"":""mod+n"",""command"":""chat.new""}]", "Control,Shift,KeyN")]
        [InlineData(@"[{""key"":""mod+shift+n"",""command"":""chat.newLocal""},{""key"":""ctrl+alt+7"",""command"":""chat.newLocal""}]", "Control,Menu,Key7")]
        [InlineData(@"[{""key"":""n"",""command"":""chat.newLocal""}]", "Control,Shift,KeyN")]
        public void NewThreadKeys_AreThoseOfT3Code(string keybindings, string expected)
        {
            string home = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(Path.Combine(home, "userdata"));
            try
            {
                if (keybindings != null)
                {
                    File.WriteAllText(Path.Combine(home, "userdata", "keybindings.json"), keybindings);
                }

                Assert.Equal(expected.Split(',').Select(key => (VirtualKeyCode)Enum.Parse(typeof(VirtualKeyCode), key)), new T3CodeClient(home).GetNewThreadKeys());
            }
            finally
            {
                Directory.Delete(home, true);
            }
        }

        [Theory]
        [InlineData("t3code://app/#/env/t3", true, false)]
        [InlineData("t3code://app/#/env/t3?view=diff", true, false)]
        [InlineData("t3code://app/#/env/t30", false, false)]
        [InlineData("t3code://app/#/other/t3", false, false)]
        [InlineData("t3code://app/#/draft/123", false, true)]
        [InlineData("t3code://app/#/settings", false, false)]
        [InlineData("https://example.com/", false, false)]
        [InlineData(null, false, false)]
        public void IsShownAt_OnlyTheThreadItself(string address, bool thread, bool newThread)
        {
            var targets = T3Target.Parse(Snapshot, "env");
            Assert.Equal(thread, targets[1].IsShownAt(address));
            Assert.Equal(newThread, targets[0].IsShownAt(address));
        }

        [Fact]
        public async Task ViewModel_SearchSettledAndTheLastThread()
        {
            var configuration = new T3CodeConfigurationImpl { ShowSettled = false, LastTarget = "t1" };
            var viewModel = NewViewModel(configuration);
            await viewModel.LoadAsync(CancellationToken.None);
            Assert.Equal("t1", viewModel.Selected.Target.Key);
            Assert.DoesNotContain(viewModel.Items, item => item.Target.Key == "t4");

            viewModel.ShowSettled = true;
            Assert.Contains(viewModel.Items, item => item.Target.Key == "t4");

            // Words of the title and of the project, in any order
            viewModel.Search = "gap busy";
            Assert.Equal("t3", Assert.Single(viewModel.Items).Target.Key);
            Assert.Equal("t3", viewModel.Accept().Target.Key);
            Assert.Equal("t3", configuration.LastTarget);

            viewModel.Search = "nothing like this";
            Assert.False(viewModel.CanSend);
            Assert.NotNull(viewModel.Message);
        }

        [Fact]
        public async Task LastThread_IsTheOneOfTheLastImage_NotOfATextOrANewThread()
        {
            var configuration = new T3CodeConfigurationImpl();
            var targets = new T3TargetList(T3Target.Parse(Snapshot, "env"));
            Assert.Null(T3CodeDestination.FindLastThread(targets, configuration.LastImageThread));

            await Choose("t2", null);
            Assert.Equal("Older", T3CodeDestination.FindLastThread(targets, configuration.LastImageThread).Title);
            await Choose("t3", "Some text");
            Assert.Equal("t2", configuration.LastImageThread);

            // The thread doesn't exist before its first message is sent: the next time the user is asked, and not an older one taken
            await Choose("project:p1", null);
            Assert.Null(T3CodeDestination.FindLastThread(targets, configuration.LastImageThread));
            // Archived since then
            Assert.Null(T3CodeDestination.FindLastThread(targets, "t5"));

            async Task Choose(string key, string text)
            {
                var viewModel = NewViewModel(configuration, text);
                await viewModel.LoadAsync(CancellationToken.None);
                viewModel.Selected = viewModel.Items.Single(item => item.Target.Key == key);
                viewModel.Accept();
            }
        }

        [Fact]
        public void Destinations_HaveTheirOwnNamesAndIcons()
        {
            var destinations = new[] { T3SendMode.Image, T3SendMode.ImageToLastThread, T3SendMode.Text }.Select(mode => new T3CodeDestination(mode, null, null, null)).ToList();
            Assert.Equal(new[] { "T3CodeImage", "T3CodeLastThread", "T3CodeText" }, destinations.Select(destination => destination.Designation));
            Assert.Equal(3, destinations.Select(destination => destination.Descriptor.DisplayName).Distinct().Count());
            Assert.Equal(3, destinations.Select(destination => destination.Descriptor.IconKey).Distinct().Count());
        }

        [Fact]
        public async Task ViewModel_FirstTime_SelectsARealThread_EmptyTextCantBeSent()
        {
            var viewModel = NewViewModel(new T3CodeConfigurationImpl(), "Text");
            await viewModel.LoadAsync(CancellationToken.None);
            Assert.Equal("t3", viewModel.Selected.Target.Key);
            Assert.True(viewModel.CanSend);
            viewModel.Text = " ";
            Assert.False(viewModel.CanSend);
        }

        [Fact]
        public async Task ViewModel_T3CodeNotRunning_ShowsWhy()
        {
            var client = new T3CodeClient(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N")));
            var viewModel = new T3SendViewModel(null, client.GetTargetsAsync, new T3CodeConfigurationImpl());
            await viewModel.LoadAsync(CancellationToken.None);
            viewModel.Search = "a";
            Assert.Contains("not running", viewModel.Message);
            Assert.False(viewModel.CanSend);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("The text of the capture\r\nwith a second line")]
        public void Window_ShowsTheThreads(string text)
        {
            RunOnSta(() =>
            {
                var viewModel = NewViewModel(new T3CodeConfigurationImpl(), text);
                var window = new T3SendWindow(viewModel) { ShowActivated = false };
                window.Show();
                Pump(() => viewModel.Items.Count > 0, 5000);
                Pump(() => false, 300);
                Assert.Equal(viewModel.Items.Count, window.TargetList.Items.Count);
                Assert.Same(viewModel.Selected, window.TargetList.SelectedItem);
                Save(window, text == null ? "image.png" : "text.png");
                window.Close();
            });
        }

        [Theory]
        [InlineData("http://192.168.1.20:3773/pair#token=ABC", "http://192.168.1.20:3773/", "ABC")]
        [InlineData(" http://10.0.0.5:3773/pair#token=A%2BB ", "http://10.0.0.5:3773/", "A+B")]
        [InlineData("https://some.example.com/pair#token=ABC", "https://some.example.com/", "ABC")]
        [InlineData("https://app.t3.codes/pair?host=http%3A%2F%2F100.64.1.2%3A3773#token=ABC", "http://100.64.1.2:3773/", "ABC")]
        [InlineData("t3code://pair?pairingUrl=http%3A%2F%2F127.0.0.1%3A3773%2Fpair%23token%3DABC", "http://127.0.0.1:3773/", "ABC")]
        [InlineData("http://some.example.com/pair#token=ABC", null, null)]
        [InlineData("http://172.32.0.1:3773/pair#token=ABC", null, null)]
        [InlineData("http://192.168.1.20:3773/pair", null, null)]
        [InlineData("file:///C:/pair#token=ABC", null, null)]
        [InlineData("ABC", null, null)]
        [InlineData(null, null, null)]
        public void PairingLink_OnlyEncryptedOrTheOwnNetwork(string text, string address, string code)
        {
            var link = T3PairingLink.Parse(text);
            Assert.Equal(address, link?.Address.AbsoluteUri);
            Assert.Equal(code, link?.Code);
        }

        [Fact]
        public async Task Computers_Pair_List_Renew_Remove()
        {
            var configuration = new T3CodeConfigurationImpl();
            var server = new FakeServer();
            var computers = new T3Computers(configuration, () => server.Http, () => { });
            await computers.AddAsync("http://192.168.1.20:3773/pair#token=CODE", CancellationToken.None);
            var computer = Assert.Single(computers.All);
            Assert.Equal("Workshop", computer.Name);
            Assert.Contains("scope=orchestration%3Aread", server.LastForm);

            // Stored encrypted, and read again by the next start
            Assert.DoesNotContain("token-1", configuration.Computers);
            computers = new T3Computers(configuration, () => server.Http, () => { });
            computer = Assert.Single(computers.All);
            var home = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            var list = await new T3CodeClient(home, computers).GetTargetsAsync(CancellationToken.None);
            Assert.Equal(new[] { "project:remote:p2", "t3", "t4", "t2", "project:remote:p1", "t1" }, list.Targets.Select(target => target.Key));
            Assert.Equal("Busy (Workshop)", list.Targets[0].Project.ToString());
            Assert.Equal("t3code://threads/remote/t3", list.Targets[1].Link);
            // T3 Code starts a new thread there from the latest one of the project
            Assert.Same(list.Targets[1], list.Targets[0].StartFrom);
            // The T3 Code of this computer isn't running: said, but the others are listed
            Assert.Contains("not running", list.Problem);

            // Expired: renewed with the key it had
            computer.TokenExpires = DateTime.UtcNow;
            await computers.GetThreadsAsync(computer, CancellationToken.None);
            Assert.Equal("token-2", computer.Token);
            Assert.Contains("subject_token=token-1", server.LastForm);

            // Revoked there
            server.Refuses = true;
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(() => computers.GetThreadsAsync(computer, CancellationToken.None));
            Assert.Contains("Workshop doesn't accept", exception.Message);

            computers.Remove(computer);
            Assert.Empty(new T3Computers(configuration, () => server.Http, () => { }).All);
        }

        [Fact]
        public async Task Computers_AKeyWhichCanDoMore_IsntKept()
        {
            var server = new FakeServer { Scope = "orchestration:read orchestration:operate" };
            var computers = new T3Computers(new T3CodeConfigurationImpl(), () => server.Http, () => { });
            await Assert.ThrowsAsync<InvalidOperationException>(() => computers.AddAsync("http://192.168.1.20:3773/pair#token=CODE", CancellationToken.None));
            Assert.Empty(computers.All);
        }

        /// <summary>
        /// Only on request, with a pairing link of a T3 Code which runs (t3 pair --scope orchestration:read)
        /// </summary>
        [Fact]
        public async Task Live_PairsAndReadsTheThreads()
        {
            string link = Environment.GetEnvironmentVariable("GREENSHOT_T3CODE_PAIR");
            Assert.SkipWhen(string.IsNullOrEmpty(link), "Set GREENSHOT_T3CODE_PAIR to a pairing link");
            var computers = new T3Computers(new T3CodeConfigurationImpl(), () => Greenshot.Base.Http.HttpService.WithoutRedirects, () => { });
            await computers.AddAsync(link, TestContext.Current.CancellationToken);
            var computer = Assert.Single(computers.All);
            string first = computer.Token;
            computer.TokenExpires = DateTime.UtcNow;
            var list = await new T3CodeClient(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N")), computers).GetTargetsAsync(TestContext.Current.CancellationToken);
            Assert.NotEqual(first, computer.Token);
            Assert.NotEmpty(list.Targets);
            TestContext.Current.TestOutputHelper?.WriteLine($"{computer.Name}: {list.Targets.Count} threads, {list.Targets.Count(target => !target.IsSettled)} not settled");
        }

        /// <summary>
        /// Checks the proofs as T3 Code does
        /// </summary>
        private sealed class FakeServer : System.Net.Http.HttpMessageHandler
        {
            private int _tokens;

            public FakeServer() => Http = new Greenshot.Base.Http.HttpService(this, TimeSpan.FromSeconds(5));

            public Greenshot.Base.Http.HttpService Http { get; }
            public string Scope { get; set; } = "orchestration:read";
            public bool Refuses { get; set; }
            public string LastForm { get; private set; }

            protected override async Task<System.Net.Http.HttpResponseMessage> SendAsync(System.Net.Http.HttpRequestMessage request, CancellationToken cancellationToken)
            {
                string path = request.RequestUri.AbsolutePath;
                if (path == "/.well-known/t3/environment")
                {
                    return Answer(@"{""environmentId"":""remote"",""label"":""Workshop""}");
                }

                var proof = request.Headers.GetValues("DPoP").Single().Split('.');
                using var header = System.Text.Json.JsonDocument.Parse(Decode(proof[0]));
                using var payload = System.Text.Json.JsonDocument.Parse(Decode(proof[1]));
                var key = header.RootElement.GetProperty("jwk");
                Assert.False(key.TryGetProperty("d", out _));
                using var ecdsa = System.Security.Cryptography.ECDsa.Create(new System.Security.Cryptography.ECParameters
                {
                    Curve = System.Security.Cryptography.ECCurve.NamedCurves.nistP256,
                    Q = new System.Security.Cryptography.ECPoint { X = Decode(key.GetProperty("x").GetString()), Y = Decode(key.GetProperty("y").GetString()) }
                });
                Assert.True(ecdsa.VerifyData(System.Text.Encoding.ASCII.GetBytes(proof[0] + "." + proof[1]), Decode(proof[2]), System.Security.Cryptography.HashAlgorithmName.SHA256));
                Assert.Equal("http://192.168.1.20:3773" + path, payload.RootElement.GetProperty("htu").GetString());
                Assert.Equal(request.Method.Method, payload.RootElement.GetProperty("htm").GetString());
                if (Refuses)
                {
                    return new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.Unauthorized);
                }

                if (path == "/oauth/token")
                {
                    LastForm = await request.Content.ReadAsStringAsync();
                    return Answer($@"{{""access_token"":""token-{++_tokens}"",""token_type"":""DPoP"",""expires_in"":3600,""scope"":""{Scope}""}}");
                }

                Assert.Equal("DPoP token-" + _tokens, request.Headers.GetValues("Authorization").Single());
                Assert.True(payload.RootElement.TryGetProperty("ath", out _));
                return Answer(Snapshot);
            }

            private static System.Net.Http.HttpResponseMessage Answer(string json) =>
                new System.Net.Http.HttpResponseMessage(System.Net.HttpStatusCode.OK) { Content = new System.Net.Http.StringContent(json) };

            private static byte[] Decode(string text) => Convert.FromBase64String(text.Replace('-', '+').Replace('_', '/').PadRight((text.Length + 3) / 4 * 4, '='));
        }

        [Fact]
        public void ComputersWindow_ShowsTheComputers()
        {
            RunOnSta(() =>
            {
                var configuration = new T3CodeConfigurationImpl();
                configuration.Computers = System.Text.Json.JsonSerializer.Serialize(new[] { new T3Computer { Name = "Workshop", Address = new Uri("http://192.168.1.20:3773/") } }).Encrypt();
                var window = new T3ComputersWindow(new T3ComputersViewModel(new T3Computers(configuration))) { ShowActivated = false, WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen };
                window.Show();
                Pump(() => false, 300);
                Assert.True(window.ActualHeight > 250);
                Save(window, "computers.png");
                window.Close();
            });
        }

        private static void Save(System.Windows.Window window, string name)
        {
            string folder = Environment.GetEnvironmentVariable("GREENSHOT_T3CODE_PREVIEW");
            if (string.IsNullOrEmpty(folder))
            {
                return;
            }

            var picture = new RenderTargetBitmap((int)window.ActualWidth, (int)window.ActualHeight, 96, 96, PixelFormats.Pbgra32);
            picture.Render(window);
            var encoder = new PngBitmapEncoder { Frames = { BitmapFrame.Create(picture) } };
            using var file = File.Create(Path.Combine(folder, name));
            encoder.Save(file);
        }

        [Fact]
        public async Task TextReader_UsesTheEngineOfTheSetting()
        {
            var rapid = new FakeEngine { IsReady = true };
            var (text, hint) = await Read(new T3TextReader(Defaults(), () => new[] { rapid }, () => InlineUiDispatcher.Instance));
            Assert.Equal("first" + Environment.NewLine + "second", text);
            Assert.Null(hint);
            Assert.Equal(0, rapid.Questions);
        }

        [Fact]
        public async Task TextReader_NotDownloaded_AsksOncePerStart_AndSaysSo()
        {
            var rapid = new FakeEngine();
            var reader = new T3TextReader(Defaults(), () => new[] { rapid }, () => InlineUiDispatcher.Instance);
            Assert.Contains("isn't downloaded", (await Read(reader)).Hint);
            Assert.Contains("isn't downloaded", (await Read(reader)).Hint);
            Assert.Equal(1, rapid.Questions);
            Assert.Equal(0, rapid.Reads);

            // Downloaded meanwhile, e.g. chosen in the settings
            rapid.IsReady = true;
            Assert.Null((await Read(reader)).Hint);
            Assert.Equal(1, rapid.Reads);
        }

        [Fact]
        public async Task TextReader_DownloadAccepted_ReadsThisCapture()
        {
            var rapid = new FakeEngine { Accepts = true };
            var (text, hint) = await Read(new T3TextReader(Defaults(), () => new[] { rapid }, () => InlineUiDispatcher.Instance));
            Assert.StartsWith("first", text);
            Assert.Null(hint);
        }

        [Fact]
        public async Task TextReader_DamagedFiles_AnotherEngineReads()
        {
            var rapid = new FakeEngine { IsReady = true, BreaksWhileReading = true };
            var (_, hint) = await Read(new T3TextReader(Defaults(), () => new[] { rapid }, () => InlineUiDispatcher.Instance));
            Assert.NotNull(hint);
        }

        [Fact]
        public async Task TextReader_PluginSwitchedOff_SaysSo_NoEngineSet_SaysNothing()
        {
            var configuration = Defaults();
            var reader = new T3TextReader(configuration, Array.Empty<IOcrEngine>, () => InlineUiDispatcher.Instance);
            Assert.Contains("Switch on the plugin RapidOcr", (await Read(reader)).Hint);
            configuration.OcrEngine = "";
            Assert.Null((await Read(reader)).Hint);
        }

        [Fact]
        public async Task TextReader_NobodyToAsk_DoesntAsk()
        {
            var rapid = new FakeEngine { Accepts = true };
            var reader = new T3TextReader(Defaults(), () => new[] { rapid }, () => InlineUiDispatcher.Instance);
            using var picture = new PictureSource();
            await reader.ReadAsync(picture, new HeadlessUserInteraction(), CancellationToken.None);
            Assert.Equal(0, rapid.Questions);
        }

        private static T3CodeConfigurationImpl Defaults()
        {
            var configuration = new T3CodeConfigurationImpl();
            configuration.ResetToDefaults();
            return configuration;
        }

        private static async Task<(string Text, string Hint)> Read(T3TextReader reader)
        {
            using var picture = new PictureSource();
            return await reader.ReadAsync(picture, new SomeUser(), CancellationToken.None);
        }

        private sealed class PictureSource : IExportSource
        {
            public bool IsModified => false;
            public Task<IImageLease> RenderAsync(SurfaceOutputSettings settings, CancellationToken cancellationToken) => Task.FromResult<IImageLease>(new Lease());
            public Task<EncodedImage> EncodeAsync(SurfaceOutputSettings settings, CancellationToken cancellationToken) => throw new NotSupportedException();
            public Task<T> UseSurfaceAsync<T>(Func<ISurface, T> use, CancellationToken cancellationToken) => throw new NotSupportedException();

            public void Dispose()
            {
            }

            private sealed class Lease : IImageLease
            {
                public Image Image { get; } = new Bitmap(60, 40);
                public void Dispose() => Image.Dispose();
            }
        }

        private sealed class SomeUser : IUserInteraction
        {
            public bool IsInteractive => true;
            public Task<T> RunWithProgressAsync<T>(string title, Func<IProgress<ProgressInfo>, CancellationToken, Task<T>> work, CancellationToken cancellationToken) => work(new Progress<ProgressInfo>(), cancellationToken);
            public Task NotifyAsync(Notification notification) => Task.CompletedTask;
            public Task<SurfaceOutputSettings> PromptOutputSettingsAsync(SurfaceOutputSettings current, CancellationToken cancellationToken) => throw new NotSupportedException();
            public Task<string> PickSaveFileAsync(SaveFileRequest request, CancellationToken cancellationToken) => throw new NotSupportedException();
            public Task<string> PickOpenFileAsync(CancellationToken cancellationToken) => throw new NotSupportedException();
            public Task<IDestination> PickDestinationAsync(IReadOnlyList<IDestination> choices, ICaptureDetails captureDetails, CancellationToken cancellationToken) => throw new NotSupportedException();
            public Task<TResult> ShowDialogAsync<TResult>(IDialogViewModel<TResult> viewModel, CancellationToken cancellationToken) => throw new NotSupportedException();
            public Task<bool?> ConfirmAsync(string title, string message, bool isError, CancellationToken cancellationToken) => throw new NotSupportedException();
        }

        private sealed class FakeEngine : IOcrEngine
        {
            public string Id => "RapidOcr";
            public string DisplayName => Id;
            public bool IsReady { get; set; }
            public bool Accepts { get; set; }
            public bool BreaksWhileReading { get; set; }
            public int Questions { get; private set; }
            public int Reads { get; private set; }

            public Task<bool> PrepareAsync(IntPtr owner, bool isChosen, CancellationToken cancellationToken)
            {
                Questions++;
                IsReady = Accepts;
                return Task.FromResult(Accepts);
            }

            public Task<List<IOcrLineFeature>> DoOcrAsync(Image image, string languageTag = null)
            {
                Reads++;
                if (BreaksWhileReading)
                {
                    IsReady = false;
                    return Task.FromResult(new List<IOcrLineFeature>());
                }

                return Task.FromResult(new[] { "first", "second" }
                    .Select(text => (IOcrLineFeature)new DetectedOcrLine(NativeRect.Empty, text, new List<OcrWordInfo>())).ToList());
            }

            public Task<List<IOcrLineFeature>> DoOcrAsync(ISurface surface, string languageTag = null) => throw new NotSupportedException();

            public Task<List<IOcrLineFeature>> DoOcrAsync(Image image, IReadOnlyList<NativeRect> parts, IProgress<OcrProgress> progress,
                Func<IReadOnlyList<NativeRect>> knownText, Func<NativeRect?> neededArea, string languageTag = null, CancellationToken cancellationToken = default) => throw new NotSupportedException();

            public IList<OcrLanguage> GetAvailableLanguages() => new List<OcrLanguage>();
        }

        /// <summary>
        /// Only on request: reads the threads of the T3 Code which runs here
        /// </summary>
        [Fact]
        public async Task Live_ReadsTheThreads()
        {
            Assert.SkipUnless(Environment.GetEnvironmentVariable("GREENSHOT_T3CODE_LIVE") == "1", "Set GREENSHOT_T3CODE_LIVE=1, needs a running T3 Code");
            var targets = (await new T3CodeClient().GetTargetsAsync(TestContext.Current.CancellationToken)).Targets;
            Assert.Contains(targets, target => target.IsNewThread);
            Assert.Contains(targets, target => !target.IsNewThread && target.Title != null);
        }

        /// <summary>
        /// Only on request, it takes the focus and the clipboard: a page in Edge stands in for the T3 Code window
        /// </summary>
        [Fact]
        public async Task Live_PastesIntoTheThreadWhichIsShown_NotIntoAnother()
        {
            string page = Environment.GetEnvironmentVariable("GREENSHOT_T3CODE_PAGE");
            Assert.SkipWhen(string.IsNullOrEmpty(page), "Set GREENSHOT_T3CODE_PAGE to the page, open in Edge at #/env/t3");
            var cancellationToken = TestContext.Current.CancellationToken;
            var targets = T3Target.Parse(Snapshot, "env");
            using var image = new Bitmap(40, 30);
            await ClipboardService.Current.SetImageAsync(image, new[] { ClipboardFormat.PNG, ClipboardFormat.DIB }, cancellationToken: cancellationToken);
            Assert.False(await new T3CodeComposer("msedge", TimeSpan.FromSeconds(3)).PasteAsync(targets[5], null, cancellationToken));
            Assert.True(await new T3CodeComposer("msedge").PasteAsync(targets[1], null, cancellationToken));
            // The page reads the clipboard a moment after the keys
            await Task.Delay(1000, cancellationToken);
            await ClipboardService.Current.SetTextAsync("first line\r\nsecond line", cancellationToken);
            Assert.True(await new T3CodeComposer("msedge").PasteAsync(targets[1], null, cancellationToken));
        }

        private static void RunOnSta(Action action)
        {
            Exception failure = null;
            var thread = new Thread(() =>
            {
                try
                {
                    action();
                }
                catch (Exception ex)
                {
                    failure = ex;
                }
                finally
                {
                    Dispatcher.CurrentDispatcher.InvokeShutdown();
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();
            if (failure != null)
            {
                throw new Exception("Failed on the STA thread", failure);
            }
        }

        private static void Pump(Func<bool> until, int milliseconds)
        {
            var watch = Stopwatch.StartNew();
            while (!until() && watch.ElapsedMilliseconds < milliseconds)
            {
                Dispatcher.CurrentDispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
                Thread.Sleep(10);
            }
        }
    }
}
