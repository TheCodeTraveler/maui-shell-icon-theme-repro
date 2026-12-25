using System.Reflection;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Graphics;

Console.WriteLine($"MAUI {typeof(Shell).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion.Split('+')[0]}, .NET {Environment.Version}");

DispatcherProvider.SetCurrent(new ConsoleDispatcher());
#pragma warning disable CS0612 // MAUI 8 can't show a window without this service.
DependencyService.RegisterSingleton<ISystemResourcesProvider>(new NoSystemResources());
#pragma warning restore CS0612
var app = new App { UserAppTheme = AppTheme.Light };
var only = args.FirstOrDefault();

const string shellXaml = """
	<Shell xmlns="http://schemas.microsoft.com/dotnet/2021/maui">
		<TabBar>
			<ShellContent Title="Home">
				<ShellContent.Icon>
					<FontImageSource Glyph="A" Color="{AppThemeBinding Light=Black, Dark=White}" />
				</ShellContent.Icon>
				<ContentPage>
					<ContentPage.ToolbarItems>
						<ToolbarItem>
							<ToolbarItem.IconImageSource>
								<FontImageSource Glyph="A" Color="{AppThemeBinding Light=Black, Dark=White}" />
							</ToolbarItem.IconImageSource>
						</ToolbarItem>
					</ContentPage.ToolbarItems>
				</ContentPage>
			</ShellContent>
		</TabBar>
	</Shell>
	""";

const string workaroundXaml = """
	<Shell xmlns="http://schemas.microsoft.com/dotnet/2021/maui" xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml">
		<Shell.Resources>
			<FontImageSource x:Key="LightHomeIcon" Glyph="A" Color="Black" />
			<FontImageSource x:Key="DarkHomeIcon" Glyph="A" Color="White" />
		</Shell.Resources>
		<TabBar>
			<ShellContent Icon="{AppThemeBinding Light={StaticResource LightHomeIcon}, Dark={StaticResource DarkHomeIcon}}">
				<ContentPage />
			</ShellContent>
		</TabBar>
	</Shell>
	""";

var shell = new Shell().LoadFromXaml(shellXaml);
var home = GetHome(shell);
ChangeTheme("bug", "ShellContent.Icon in XAML", shell, () => GetColor(home.Icon));
ChangeTheme("bug", "Icon of its Tab", shell, () => GetColor(((ShellSection)home.Parent).Icon));
ChangeTheme("control", "ToolbarItem.IconImageSource in XAML", shell, () => GetColor(((ContentPage)home.Content).ToolbarItems[0].IconImageSource));

ChangeThemeOfIcon("bug", "Page.IconImageSource", icon => new TabbedPage { Children = { new ContentPage { IconImageSource = icon } } });
ChangeThemeOfIcon("bug", "Page.BackgroundImageSource", icon => new ContentPage { BackgroundImageSource = icon });
ChangeThemeOfIcon("bug", "Slider.ThumbImageSource", icon => new ContentPage { Content = new Slider { ThumbImageSource = icon } });
ChangeThemeOfIcon("control", "Image.Source", icon => new ContentPage { Content = new Image { Source = icon } });
ChangeThemeOfIcon("control", "Button.ImageSource", icon => new ContentPage { Content = new Button { ImageSource = icon } });

ChangeThemeOfBrush("bug", "Shadow.Brush", brush => new Border { Shadow = new Shadow { Brush = brush } });
ChangeThemeOfBrush("control", "Border.Stroke", brush => new Border { Stroke = brush });
ChangeThemeOfBrush("control", "VisualElement.Background", brush => new Border { Background = brush });

var workaroundShell = new Shell().LoadFromXaml(workaroundXaml);
var workaroundHome = GetHome(workaroundShell);
ChangeTheme("workaround", "ShellContent.Icon in XAML", workaroundShell, () => GetColor(workaroundHome.Icon));
ChangeTheme("workaround", "Icon of its Tab", workaroundShell, () => GetColor(((ShellSection)workaroundHome.Parent).Icon));

void ChangeThemeOfIcon(string kind, string property, Func<ImageSource, Page> createPage)
{
	var icon = new FontImageSource { Glyph = "A" };
	icon.SetAppThemeColor(FontImageSource.ColorProperty, light: Colors.Black, dark: Colors.White);
	ChangeTheme(kind, property, createPage(icon), () => icon.Color);
}

void ChangeThemeOfBrush(string kind, string property, Func<Brush, View> createView)
{
	var brush = new SolidColorBrush();
	brush.SetAppThemeColor(SolidColorBrush.ColorProperty, light: Colors.Black, dark: Colors.White);
	ChangeTheme(kind, property, new ContentPage { Content = createView(brush) }, () => brush.Color);
}

void ChangeTheme(string kind, string property, Page shownPage, Func<Color> readColor)
{
	if (only is not null && only != kind)
		return;

	if (shownPage.Window is null)
		app.Show(shownPage);

	var light = readColor();
	app.UserAppTheme = AppTheme.Dark;
	Console.WriteLine($"{kind}: {property} | light = {light.ToHex()} | after the change to dark = {readColor().ToHex()}");
	app.UserAppTheme = AppTheme.Light;
}

static ShellContent GetHome(Shell shell) => shell.Items[0].Items[0].Items[0];
static Color GetColor(ImageSource icon) => ((FontImageSource)icon).Color;

class App : Application
{
	Page? _page;

	public void Show(Page page)
	{
		_page = page;
		((IApplication)this).CreateWindow(null);
	}

	protected override Window CreateWindow(IActivationState? activationState) => new(_page!);
}

// Without a platform there is no dispatcher, so this one runs everything right away.
class ConsoleDispatcher : IDispatcherProvider, IDispatcher
{
	public IDispatcher GetForCurrentThread() => this;
	public bool IsDispatchRequired => false;
	public bool Dispatch(Action action) { action(); return true; }
	public bool DispatchDelayed(TimeSpan delay, Action action) => throw new NotSupportedException();
	public IDispatcherTimer CreateTimer() => throw new NotSupportedException();
}

#pragma warning disable CS0612
class NoSystemResources : ISystemResourcesProvider
{
	public IResourceDictionary GetSystemResources() => new ResourceDictionary();
}
