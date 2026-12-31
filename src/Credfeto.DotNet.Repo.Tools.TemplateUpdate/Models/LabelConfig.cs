using System.Collections.Generic;
using System.Diagnostics;

namespace Credfeto.DotNet.Repo.Tools.TemplateUpdate.Models;

[DebuggerDisplay(
    "Name: {Name}, Description: {Description}, Color: {Colour}, Paths: {Paths}, PathExclusions: {PathsExclude}, PreviousName: {PreviousName}"
)]
internal readonly record struct LabelConfig(
    string Name,
    string Description,
    string Colour,
    IReadOnlyList<string> Paths,
    IReadOnlyList<string> PathsExclude,
    string? PreviousName = null
);
