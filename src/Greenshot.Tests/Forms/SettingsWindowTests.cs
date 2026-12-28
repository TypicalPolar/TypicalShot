/*
 * Greenshot - a free and open source screenshot tool
 * Copyright (C) 2007-2026 Thomas Braun, Jens Klingen, Robin Krom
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
using System.Linq;
using System.Threading;
using Greenshot.Base.Interfaces;
using Greenshot.Ai.Views;
using Greenshot.Base.Core;
using Greenshot.Base.Core.Enums;
using Greenshot.Base.Wpf;
using Greenshot.Plugins.Views;
using Greenshot.Settings.ViewModels;
using Greenshot.Settings.Views;
using Xunit;
using Greenshot.Base.Languages;
using Greenshot.Plugin.Box;
using Greenshot.Plugin.Dropbox;
using Greenshot.Plugin.Atlassian.Jira;
using Greenshot.Plugin.Office;

namespace Greenshot.Tests.Forms
{
    public class SettingsWindowTests
    {
        private static readonly string PreviewFolder = Environment.GetEnvironmentVariable("GREENSHOT_SETTINGS_PREVIEW");

        private readonly ITestOutputHelper _output;

        static SettingsWindowTests()
        {
            if (!string.IsNullOrEmpty(PreviewFolder))
            {
                // WPF draws nothing while the session of Windows is disconnected, unless this is set before it starts
                AppContext.SetSwitch("Switch.System.Windows.Media.ShouldRenderEvenWhenNoDisplayDevicesAreAvailable", true);
            }
        }

        public SettingsWindowTests(ITestOutputHelper output)
        {
            _output = output;
            TestEnvironment.EnsureInitialized();
        }


        [Fact]
        public async System.Threading.Tasks.Task WindowsAppHelper_NegativeLookup_IsCached()
        {
            string nonExistentApp = "Definitely_Not_A_Real_App_987654.exe";
            var sw = System.Diagnostics.Stopwatch.StartNew();
            var result1 = await WindowsAppHelper.GetAppLogoAsync(nonExistentApp);
            long firstLookupMs = sw.ElapsedMilliseconds;
            Assert.Null(result1);

            sw.Restart();
            var result2 = await WindowsAppHelper.GetAppLogoAsync(nonExistentApp);
            long secondLookupMs = sw.ElapsedMilliseconds;
            Assert.Null(result2);

            // Second lookup must be cached and essentially instantaneous (< 10ms)
            Assert.True(secondLookupMs < 15, $"Second negative lookup should be cached (took {secondLookupMs}ms vs {firstLookupMs}ms)");
        }

        [Fact]
        public void SettingsViewModel_SameHotkeyTwice_MarksBothRows()
        {
            var viewModel = new SettingsViewModel();
            var rows = viewModel.Hotkeys.Where(h => h.CanChange && h.IsEditable).ToList();
            Assert.True(rows.Count >= 2, "The built-in recipes have at least two hotkeys which can be changed");

            rows[0].HotkeyString = "Ctrl + Alt + Shift + F12";
            rows[1].HotkeyString = "Ctrl + Alt + Shift + F12";

            Assert.True(rows[0].HasErrors);
            Assert.True(rows[1].HasErrors);
            Assert.Contains(rows[1].Label, rows[0].ConflictText);
            Assert.NotEmpty(rows[0].GetErrors(nameof(RecipeHotkeyViewModel.HotkeyString)).Cast<object>());

            // Another key for the second one: no conflict any more
            rows[1].HotkeyString = "Ctrl + Alt + Shift + F11";
            Assert.False(rows[0].HasConflict);
            Assert.False(rows[1].HasErrors);
        }

        [Fact]
        public void SettingsViewModel_CanBeInstantiated()
        {
            var viewModel = new SettingsViewModel();
            Assert.NotNull(viewModel.CoreConfiguration);
            Assert.NotNull(viewModel.EditorConfiguration);
            Assert.NotNull(viewModel.ImageFormats);
            Assert.NotNull(viewModel.Destinations);
            Assert.NotNull(viewModel.Plugins);
            Assert.NotNull(viewModel.ClipboardFormats);
            Assert.NotEmpty(viewModel.ClipboardFormats);
        }

        [Fact]
        public void PluginTranslations_AreLoadedCorrectly()
        {
            Assert.Equal("Upload to Box", Texts.Get<IBoxLanguage>().UploadMenuItem);
            Assert.Equal("Image format", Texts.Get<IBoxLanguage>().LabelUploadFormat);
            Assert.Equal("Link to clipboard", Texts.Get<IBoxLanguage>().LabelAfterUploadLinkToClipBoard);
            Assert.Equal("Upload to Dropbox", Texts.Get<IDropboxLanguage>().UploadMenuItem);
            Assert.Equal("Upload to Jira", Texts.Get<IJiraLanguage>().UploadMenuItem);
            Assert.Equal("Office settings", Texts.Get<IOfficeLanguage>().SettingsTitle);
            Assert.Equal("Lock aspect ratio of the image", Texts.Get<IOfficeLanguage>().WordLockaspect);
            Assert.Equal("Slide layout for exported captures", Texts.Get<IOfficeLanguage>().PowerpointSlideLayout);
            Assert.Equal("Email format for new emails", Texts.Get<IOfficeLanguage>().OutlookEmailFormat);
        }

        [Fact]
        public void SettingsViewModel_PrintColorModes_SynchronizeCorrectly()
        {
            var viewModel = new SettingsViewModel();

            // Set to Grayscale
            viewModel.PrintGrayscale = true;
            Assert.True(viewModel.PrintGrayscale);
            Assert.False(viewModel.PrintColor);
            Assert.False(viewModel.PrintMonochrome);
            Assert.True(viewModel.CoreConfiguration.OutputPrintGrayscale);
            Assert.False(viewModel.CoreConfiguration.OutputPrintMonochrome);

            // Set to Monochrome
            viewModel.PrintMonochrome = true;
            Assert.True(viewModel.PrintMonochrome);
            Assert.False(viewModel.PrintColor);
            Assert.False(viewModel.PrintGrayscale);
            Assert.False(viewModel.CoreConfiguration.OutputPrintGrayscale);
            Assert.True(viewModel.CoreConfiguration.OutputPrintMonochrome);

            // Set to Color
            viewModel.PrintColor = true;
            Assert.True(viewModel.PrintColor);
            Assert.False(viewModel.PrintGrayscale);
            Assert.False(viewModel.PrintMonochrome);
            Assert.False(viewModel.CoreConfiguration.OutputPrintGrayscale);
            Assert.False(viewModel.CoreConfiguration.OutputPrintMonochrome);
        }

        [Fact]
        public void FixedToEnabledConverter_EvaluatesConstantAndBooleanFlags()
        {
            var converter = new FixedToEnabledConverter();
            var config = new CoreConfigurationImpl();

            // Normal property is not constant by default -> enabled (true)
            var result = converter.Convert(config, typeof(bool), nameof(ICoreConfiguration.OutputFilePath), null);
            Assert.Equal(true, result);

            // MultiBinding with true flag -> enabled
            var multiResultEnabled = converter.Convert(new object[] { true, config }, typeof(bool), nameof(ICoreConfiguration.OutputFilePath), null);
            Assert.Equal(true, multiResultEnabled);

            // MultiBinding with false flag (e.g. ExpertMode disabled) -> disabled (false)
            var multiResultDisabled = converter.Convert(new object[] { false, config }, typeof(bool), nameof(ICoreConfiguration.OutputFilePath), null);
            Assert.Equal(false, multiResultDisabled);
        }

        [Fact]
        public void SettingsWindow_CanBeInstantiatedOnStaThread()
        {
            Exception threadEx = null;
            var thread = new Thread(() =>
            {
                try
                {
                    var window = new SettingsWindow();
                    Assert.NotNull(window);
                    Assert.NotNull(window.DataContext);

                    var windowWithPlugin = new SettingsWindow("Jira");
                    Assert.NotNull(windowWithPlugin);
                }
                catch (Exception ex)
                {
                    threadEx = ex;
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();

            Assert.Null(threadEx);
        }

        [Fact]
        public void SettingsWindow_HasTheAiToolsAndPluginsPages_AndSelectsTabsByName()
        {
            Exception threadEx = null;
            var thread = new Thread(() =>
            {
                try
                {
                    var window = new SettingsWindow();
                    // The full version: the pages are their own controls, Greenshot Light doesn't have them
                    Assert.IsType<AiToolsSettingsPage>(window.AiToolsTabItem.Content);
                    Assert.IsType<PluginsSettingsPage>(window.PluginsTabItem.Content);

                    window.SelectTab("plugins");
                    Assert.Same(window.PluginsTabItem, window.SettingsTabControl.SelectedItem);
                    // By name, not by index: the expert tab comes after the AI tools and plugins tabs
                    if (((SettingsViewModel)window.DataContext).IsExpertTabVisible)
                    {
                        window.SelectTab("expert");
                        Assert.Same(window.ExpertTabItem, window.SettingsTabControl.SelectedItem);
                    }
                }
                catch (Exception ex)
                {
                    threadEx = ex;
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();

            Assert.Null(threadEx);
        }

        [Fact]
        public void SettingsWindow_CaptureTab_SwitchesTheKeysPanel()
        {
            Exception threadEx = null;
            var thread = new Thread(() =>
            {
                try
                {
                    var window = new SettingsWindow { ShowActivated = false };
                    window.SettingsTabControl.SelectedIndex = 1;
                    window.Show();
                    window.UpdateLayout();
                    // The settings work on a copy until they are saved, nothing of the user changes here
                    var configuration = ((SettingsViewModel)window.DataContext).CoreConfiguration;
                    var checkBox = Assert.Single(FindAll<System.Windows.Controls.CheckBox>(window), box => Equals(box.Content, Texts.Settings.CaptureShowKeys));
                    configuration.CaptureHelpVisible = true;
                    checkBox.IsChecked = false;
                    Assert.False(configuration.CaptureHelpVisible);
                    checkBox.IsChecked = true;
                    Assert.True(configuration.CaptureHelpVisible);

                    window.Close();
                }
                catch (Exception ex)
                {
                    threadEx = ex;
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();

            Assert.Null(threadEx);
        }

        /// <summary>
        /// Every page is laid out once, with the switches and rows of the shared style. With the environment variable GREENSHOT_SETTINGS_PREVIEW
        /// the pages are saved as pictures into that folder, in the dark and the light theme, to look at a change of the style.
        /// </summary>
        [Fact]
        public void SettingsWindow_EveryPage_IsShown()
        {
            Exception threadEx = null;
            var thread = new Thread(() =>
            {
                try
                {
                    if (string.IsNullOrEmpty(PreviewFolder))
                    {
                        ShowPages(null, null);
                        return;
                    }

                    var theme = ThemeManager.Instance.Theme;
                    try
                    {
                        ThemeManager.Instance.Theme = UiTheme.Dark;
                        ShowPages(PreviewFolder, "dark");
                        SavePluginOptions(PreviewFolder, "dark");
                        SaveOtherWindows(PreviewFolder, "dark");
                        ThemeManager.Instance.Theme = UiTheme.Light;
                        ShowPages(PreviewFolder, "light");
                        SavePluginOptions(PreviewFolder, "light");
                        SaveOtherWindows(PreviewFolder, "light");
                    }
                    finally
                    {
                        ThemeManager.Instance.Theme = theme;
                    }
                }
                catch (Exception ex)
                {
                    threadEx = ex;
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();

            Assert.Null(threadEx);
        }

        private static void ShowPages(string folder, string name)
        {
            var window = new SettingsWindow { ShowActivated = false };
            var viewModel = (SettingsViewModel)window.DataContext;
            foreach (string pluginName in Greenshot.Plugins.PluginCatalog.PluginNames)
            {
                viewModel.AddPluginName(pluginName, pluginName != "Box" && pluginName != "Dropbox" && pluginName != "Atlassian");
            }

            // The tests have no destinations of the program
            foreach (string destination in new[] { "Editor", "Clipboard", "Save as", "Save directly", "Printer", "E-Mail" })
            {
                viewModel.AddDestinationName("Test " + destination, destination != "Printer");
            }

            // With their icons: the ones of TypicalShot, and the picture of a program
            string[] icons = { DestinationIcons.Greenshot, DestinationIcons.Symbol("ClipboardFilled"), DestinationIcons.Symbol("SaveFilled"), DestinationIcons.Symbol("PhotoAiFilled"), DestinationIcons.Symbol("PrintFilled"),
                DestinationIcons.Symbol("DraftsFilled") };
            var named = viewModel.Destinations.Where(item => item.Designation?.StartsWith("Test ") == true).ToList();
            foreach (var item in named)
            {
                item.Destination = new IconDestination(item.Designation, icons[named.IndexOf(item) % icons.Length]);
                item.IconSource = item.IconSymbol == null ? AppIcon.Small : null;
            }

            window.Show();
            foreach (System.Windows.Controls.TabItem page in window.SettingsTabControl.Items)
            {
                window.SettingsTabControl.SelectedItem = page;
                window.UpdateLayout();
                window.Dispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.ApplicationIdle);
                Assert.False(string.IsNullOrEmpty(PageList.GetSymbol(page)), $"{page.Header} has no icon");
                if (page == window.PluginsTabItem)
                {
                    Assert.Equal(viewModel.Plugins.Count, viewModel.EnabledPlugins.Count + viewModel.DisabledPlugins.Count);
                }

                if (page == window.DestinationsTabItem)
                {
                    MoveWithTheButton(window, viewModel);
                }

                if (folder != null)
                {
                    SavePicture(window, System.IO.Path.Combine(folder, $"{name}-{window.SettingsTabControl.SelectedIndex:00}.png"));
                    // The part of a long page below
                    var scroll = FindAll<System.Windows.Controls.ScrollViewer>(window).OrderByDescending(viewer => viewer.ScrollableHeight).First();
                    for (int part = 1; scroll.VerticalOffset < scroll.ScrollableHeight && part < 6; part++)
                    {
                        scroll.ScrollToVerticalOffset(scroll.VerticalOffset + scroll.ViewportHeight - 40);
                        window.UpdateLayout();
                        SavePicture(window, System.IO.Path.Combine(folder, $"{name}-{window.SettingsTabControl.SelectedIndex:00}-{part}.png"));
                    }
                }
            }

            window.Close();
        }

        /// <summary>
        /// The options of the plugins, only for the pictures
        /// </summary>
        private static void SavePluginOptions(string folder, string name)
        {
            IniConfigHelper.EnsureSection<Greenshot.Plugin.Atlassian.Jira.IJiraConfiguration>(() => new Greenshot.Plugin.Atlassian.Jira.JiraConfigurationImpl());
            IniConfigHelper.EnsureSection<Greenshot.Plugin.Atlassian.Confluence.IConfluenceConfiguration>(() => new Greenshot.Plugin.Atlassian.Confluence.ConfluenceConfigurationImpl());
            IniConfigHelper.EnsureSection<IOfficeConfiguration>(() => new OfficeConfigurationImpl());
            // The folders of the plugins are next to the settings, which are only in memory here
            var configuration = Dapplo.Ini.IniConfigRegistry.Get();
            configuration.GetType().GetProperty(nameof(configuration.LoadedFromPath)).SetValue(configuration, System.IO.Path.Combine(folder, "greenshot.ini"));

            var plugins = new Greenshot.Base.Interfaces.Plugin.IGreenshotPlugin[]
            {
                new BoxPlugin(), new OfficePlugin(), new Greenshot.Plugin.Atlassian.AtlassianPlugin(), new Greenshot.Plugin.Collage.CollagePlugin(),
                new Greenshot.Plugin.CustomUploader.CustomUploaderPlugin(), new Greenshot.Plugin.ExternalCommand.ExternalCommandPlugin(),
                new Greenshot.Plugin.GreenBoard.GreenBoardPlugin(), new Greenshot.Plugin.Pdf.PdfPlugin(), new Greenshot.Plugin.RapidOcr.RapidOcrPlugin(),
                new Greenshot.Plugin.RecipeEditor.RecipeEditorPlugin(), new Greenshot.Plugin.Zxing.ZxingPlugin()
            };
            foreach (var plugin in plugins)
            {
                string file = System.IO.Path.Combine(folder, $"{name}-options-{plugin.GetType().Name}");
                try
                {
                    var services = new Greenshot.Tests.Plugins.TestPluginServices();
                    plugin.ConfigureServices(services);
                    var view = (System.Windows.UIElement)services.CreateSettingsView(((Greenshot.Base.Interfaces.Plugin.IConfigurablePlugin)plugin).CreateSettingsViewModel(null));
                    var window = new System.Windows.Window
                    {
                        Width = 660, SizeToContent = System.Windows.SizeToContent.Height, WindowStyle = System.Windows.WindowStyle.None, ShowActivated = false,
                        Background = ThemeManager.Instance.BackgroundBrush, Content = new System.Windows.Controls.Border { Padding = new System.Windows.Thickness(22), Child = view }
                    };
                    window.Show();
                    window.UpdateLayout();
                    foreach (var expander in FindAll<System.Windows.Controls.Expander>(window).ToList())
                    {
                        expander.IsExpanded = true;
                    }

                    window.UpdateLayout();
                    SavePicture(window, file + ".png");
                    window.Close();
                }
                catch (Exception ex)
                {
                    // A plugin which needs more than the tests have has no picture, the others still do
                    System.IO.File.WriteAllText(file + ".txt", ex.ToString());
                }
            }
        }

        private sealed class IconDestination : DestinationBase
        {
            public IconDestination(string name, string iconKey)
            {
                Designation = name;
                Descriptor = new DestinationDescriptor(name, iconKey: iconKey);
            }

            public override string Designation { get; }
            public override DestinationDescriptor Descriptor { get; }
            public override System.Threading.Tasks.Task<ExportResult> ExportAsync(ExportRequest request, System.Threading.CancellationToken cancellationToken) => throw new NotSupportedException();
        }

        private static void MoveWithTheButton(SettingsWindow window, SettingsViewModel viewModel)
        {
            var row = viewModel.Destinations.First(item => item.Designation == "Test Clipboard");
            int index = viewModel.Destinations.IndexOf(row);
            var button = FindAll<System.Windows.Controls.Button>(window).Single(item => item.Name == "MoveUp" && item.DataContext == row);
            button.RaiseEvent(new System.Windows.RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
            Assert.Equal(index - 1, viewModel.Destinations.IndexOf(row));
            window.UpdateLayout();
            // Visible as if the mouse was there
            var buttons = (System.Windows.Controls.StackPanel)System.Windows.Media.VisualTreeHelper.GetParent(FindAll<System.Windows.Controls.Button>(window).Single(item => item.Name == "MoveUp" && item.DataContext == row));
            buttons.Opacity = 1;
        }

        /// <summary>
        /// Other windows with groups, only for the pictures
        /// </summary>
        private static void SaveOtherWindows(string folder, string name)
        {
            var windows = new System.Windows.Window[]
            {
                new Greenshot.Plugin.Print.PrintOptionsWindow(), new Greenshot.Editor.Views.TextObfuscationWindow(),
                new System.Windows.Window { Title = "HotkeyEditor", SizeToContent = System.Windows.SizeToContent.WidthAndHeight, Content = new Greenshot.Base.Wpf.Views.HotkeyEditorView { DataContext = new Greenshot.Base.Wpf.ViewModels.HotkeyEditorViewModel(), Visibility = System.Windows.Visibility.Visible } }
            };
            for (int index = 0; index < windows.Length; index++)
            {
                windows[index].ShowActivated = false;
                windows[index].Show();
                windows[index].UpdateLayout();
                SavePicture(windows[index], System.IO.Path.Combine(folder, $"{name}-window-{index}.png"));
                windows[index].Close();
            }
        }

        private static void SavePicture(System.Windows.Window window, string file)
        {
            window.Dispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.ApplicationIdle);
            var picture = new System.Windows.Media.Imaging.RenderTargetBitmap((int)window.ActualWidth, (int)window.ActualHeight, 96, 96, System.Windows.Media.PixelFormats.Pbgra32);
            picture.Render(window);
            var encoder = new System.Windows.Media.Imaging.PngBitmapEncoder { Frames = { System.Windows.Media.Imaging.BitmapFrame.Create(picture) } };
            using var stream = System.IO.File.Create(file);
            encoder.Save(stream);
        }

        private static System.Collections.Generic.IEnumerable<T> FindAll<T>(System.Windows.DependencyObject parent) where T : System.Windows.DependencyObject
        {
            for (int index = 0; index < System.Windows.Media.VisualTreeHelper.GetChildrenCount(parent); index++)
            {
                var child = System.Windows.Media.VisualTreeHelper.GetChild(parent, index);
                if (child is T match)
                {
                    yield return match;
                }

                foreach (var descendant in FindAll<T>(child))
                {
                    yield return descendant;
                }
            }
        }

        [Fact]
        public void UnlistedDestinationNames_SkipsDestinationsWhichHaveARow()
        {
            var config = new CoreConfigurationImpl();
            config.ResetToDefaults();
            config.ExcludeDestinations = new System.Collections.Generic.List<string> { "Printer", "Box" };
            config.BlockedDestinations = new System.Collections.Generic.List<string> { "box", "Picker" };
            config.AllowedDestinations = new System.Collections.Generic.List<string>();

            // Printer is registered and switched off by the user: it has its row, a second one would keep it switched off
            var names = SettingsViewModel.UnlistedDestinationNames(config, new[] { "printer", "FileDefault" });

            Assert.Equal(new[] { "Box" }, names);
        }

        [Fact]
        public void SettingsViewModel_PluginSelection_ControlsAndPropertiesWork()
        {
            var viewModel = new SettingsViewModel();
            Assert.NotNull(viewModel.Plugins);

            // Test SelectPluginByName with invalid/empty
            viewModel.SelectPluginByName(null);
            viewModel.SelectPluginByName("");

            if (viewModel.Plugins.Count > 0)
            {
                var first = viewModel.Plugins[0];
                viewModel.SelectPluginByName(first.Name);
                Assert.Equal(first, viewModel.SelectedPlugin);

                if (viewModel.HasSelectedPluginControl)
                {
                    Assert.NotNull(viewModel.SelectedPluginControl);
                    Assert.Equal(System.Windows.Visibility.Visible, viewModel.SelectedPluginControlVisibility);
                    Assert.Equal(System.Windows.Visibility.Collapsed, viewModel.NoSelectedPluginControlVisibility);
                }
                else
                {
                    Assert.Null(viewModel.SelectedPluginControl);
                    Assert.Equal(System.Windows.Visibility.Collapsed, viewModel.SelectedPluginControlVisibility);
                    Assert.Equal(System.Windows.Visibility.Visible, viewModel.NoSelectedPluginControlVisibility);
                }
            }
        }

        [Fact]
        public void SettingsWindow_GroupBoxUsesTheSharedStyle()
        {
            Exception threadEx = null;
            var thread = new Thread(() =>
            {
                try
                {
                    var window = new SettingsWindow();
                    // The shared GroupBox style (SettingsStyles.xaml) is the one the settings groups and the AI tab use
                    var style = Assert.IsType<System.Windows.Style>(window.FindResource(typeof(System.Windows.Controls.GroupBox)));
                    var padding = Assert.Single(style.Setters, s => s is System.Windows.Setter st && st.Property == System.Windows.Controls.Control.PaddingProperty) as System.Windows.Setter;
                    Assert.NotNull(padding);
                    Assert.Equal(new System.Windows.Thickness(14, 0, 14, 0), padding.Value);
                }
                catch (Exception ex)
                {
                    threadEx = ex;
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();

            Assert.Null(threadEx);
        }

        [Fact]
        public void SettingsWindow_NumberBoxUsesTheSharedTextBoxTemplate()
        {
            Exception threadEx = null;
            var thread = new Thread(() =>
            {
                try
                {
                    var window = new SettingsWindow();
                    // The local style of the settings (a margin) bases on GreenshotTextBoxStyle: the text box keeps the shared,
                    // rounded template. BasedOn="{StaticResource {x:Type TextBox}}" left it with the Windows template.
                    var textBox = Assert.IsType<System.Windows.Controls.TextBox>(window.FindName("IconSizeTextBox"));
                    textBox.ApplyTemplate();
                    Assert.IsType<System.Windows.Controls.Border>(textBox.Template.FindName("Bd", textBox));
                }
                catch (Exception ex)
                {
                    threadEx = ex;
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();

            Assert.Null(threadEx);
        }

        [Fact]
        public void SettingsWindow_TabStylesComeFromTheSharedDictionary()
        {
            Exception threadEx = null;
            var thread = new Thread(() =>
            {
                try
                {
                    var window = new SettingsWindow();
                    // TabControl and TabItem styles are defined once in TabStyles.xaml and used by the settings window
                    var tabControlStyle = Assert.IsType<System.Windows.Style>(window.FindResource(typeof(System.Windows.Controls.TabControl)));
                    Assert.NotNull(tabControlStyle);
                    var tabItemStyle = Assert.IsType<System.Windows.Style>(window.FindResource(typeof(System.Windows.Controls.TabItem)));
                    Assert.Contains(tabItemStyle.Setters, s => s is System.Windows.Setter st && st.Property == System.Windows.Controls.Control.TemplateProperty);
                }
                catch (Exception ex)
                {
                    threadEx = ex;
                }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();

            Assert.Null(threadEx);
        }
    }
}
