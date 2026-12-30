# PHX.Validation

Checks for arguments and values. The [README](README.md) says what there is and how to use it.

- Build: `dotnet build Phx.Validation.sln`
- Test: `dotnet test Phx.Validation.sln`, with the environment variable `DOTNET_ROLL_FORWARD=Major` if .NET 7 is not installed
- Tests are written with PHX.Test, in Given/When/Then steps that are whole sentences.
- Each `Cobalt.props` is generated from the `cobalt.manifest.mjs` beside it. Keep the two the same.
- This repository is public. Put nothing private in it.

## Memory

The folder `.memory` has notes on what you need to know to work here and cannot see in the code or the README.

| Note | Read it before you |
| --- | --- |
| [validations.md](.memory/validations.md) | add or change a check, or the message of a failure |

Update them in the same commit as your work: correct what your change makes wrong, and add what the next one would have to
find out again. Write what is true now, briefly.
