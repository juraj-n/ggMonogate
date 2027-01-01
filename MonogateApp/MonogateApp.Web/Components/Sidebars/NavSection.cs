namespace MonogateApp.Web.Components.Sidebars;

public record NavItem(string Label, string? Path);

public record NavSection(string Title, NavItem[] Items);