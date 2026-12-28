using System;
using System.Windows.Controls;
using Dapplo.Ini;
using Greenshot.Plugin.Office.OfficeInterop;

namespace Greenshot.Plugin.Office.Views
{
    /// <summary>
    /// The options of the Office destinations, a group for each application
    /// </summary>
    public partial class OfficeConfigurationView : UserControl
    {
        public IOfficeConfiguration Config { get; }

        public Array SlideLayouts => Enum.GetValues(typeof(PpSlideLayout));

        public OfficeConfigurationView()
        {
            Config = IniConfigRegistry.GetSection<IOfficeConfiguration>();
            DataContext = this;
            InitializeComponent();
        }
    }
}
