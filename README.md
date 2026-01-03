# Umbraco Localization Extensions

<img src="docs/img/logo.png?raw=true" alt="Umbraco Localization Extensions" width="250" align="right" />

[![NuGet release](https://img.shields.io/nuget/v/Our.Umbraco.Extensions.Localization.svg)](https://www.nuget.org/packages/Our.Umbraco.Extensions.Localization/)

## Getting started

This package is supported on Umbraco v10-v13

### Installation

Localization Extensions is available via [NuGet](https://www.nuget.org/packages/Our.Umbraco.Extensions.Localization/).

To install with the .NET CLI, run the following command:

    $ dotnet add package Our.Umbraco.Extensions.Localization

To install from within Visual Studio, use the NuGet Package Manager UI or run the following command:

    PM> Install-Package Our.Umbraco.Extensions.Localization

## Usage

Localization Extensions provides some helpful tools for working with localized content in Umbraco.

### Published Content

Umbraco's `Name()` returns the name of an `IPublishedContent` item for the current culture. The `NameOrDefault()` extension can be used on `IPublishedContent` to get the node name for the current culture or fallback to the default culture if no value is found.

## Contribution guidelines

To raise a new bug, create an issue on the GitHub repository. To fix a bug or add new features, fork the repository and send a pull request with your changes. Feel free to add ideas to the repository's issues list if you would to discuss anything related to the library.

### Who do I talk to?

This project is maintained by [Callum Whyte](https://callumwhyte.com/) and contributors. If you have any questions about the project please raising an issue on GitHub.

## License

Copyright &copy; 2026 [Callum Whyte](https://callumwhyte.com/), and other contributors

Licensed under the [MIT License](LICENSE.md).