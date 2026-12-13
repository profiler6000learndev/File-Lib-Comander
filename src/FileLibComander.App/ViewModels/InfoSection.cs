namespace FileLibComander.App.ViewModels;

// Ein Abschnitt im Info-Panel. Überschrift und Hinweis sind optional (leer = keiner).
// Der Hinweis steht fett unter dem Text.
public sealed record InfoSection(string Heading, string Body, string Hint = "");
