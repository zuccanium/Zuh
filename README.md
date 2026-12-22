# (っ◔◡◔)っ Zuh

[![Zuh CI unit tests](https://github.com/zuccanium/Zuh/actions/workflows/run-tests.yaml/badge.svg)](https://github.com/zuccanium/Zuh/actions/workflows/run-tests.yaml)

Zuh is a domain-specific programming language for defining schemas that transpile to JSON schema and (in the future) more targets! it's designed for minimal code repetition and and clean syntax.

[examples](./examples) | [specification](./spec) | [extensions](./extensions)

## origin

Zuh was created as a sidequest from a larger project because none of the other options fit the constraints. i needed something to define schemas for text localization YAMLs, but
- raw JSON schemas were a pain to type.
- the tool to convert from typescript to JSON schema didn't work cleanly in mock-fs-based unit tests.

so i made Zuh to fix both of those problems!

> [!NOTE]
> the name "Zuh" doesn't come from anywhere; it was a completely arbitrary placeholder that just stuck.

## installation/usage
### CLI

Zuh can be used via its [CLI](./Zuh.Compiler.Cli). however, until publication in a proper package manager, the CLI should be used via
```bash
dotnet run --project [path to Zuh.Compiler.Cli] -- [remaining args]
```

### by reference

Zuh can also be used via a project/package reference. this is only really useful if you need to dependency inject a custom import handler for unit testing or something.
> [!NOTE]
> everything important should have XML documentation, but if something is notably missing, feel free to make a pull request!

## development progress

as of writing this, Zuh is still **very much** in development. the main remaining things are 
- **documentation**: everything needs to be documented.
- **extension polishing**: the extension is in a workable state, but it's missing things like autocomplete and hover information. there are also probably a few bugs to figure out.
- **refactoring**: right now, the AST is doing the job of both an AST and a CST; it would be nice to separate the two. it would also be cool to make the analyzer more dynamic so the extension doesn't have to recalculate everything frequently (hard).

## contributing

feel free to do so. if you want to help with any of the things listed above ^ in the development progress section, i would be more than happy to review a pull request.