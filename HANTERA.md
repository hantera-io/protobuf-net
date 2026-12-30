# Hantera's version of protobuf-net

This is [protobuf-net](https://github.com/protobuf-net/protobuf-net) 3.4.68 with one change, published as `Hantera.protobuf-net`. It is not made or endorsed by the protobuf-net authors. The license is the same: [Apache 2.0](Licence.txt).

## Changes

- **`src/protobuf-net/Meta/ValueMember.cs`**: a struct with a `bool ShouldSerialize()` method decides whether members that hold it are written. Without it, a struct is always written, if only as an empty message. The data is still ordinary protobuf.

`protobuf-net.Core` is unchanged, so the package uses the official one.

## Branches

- `main` follows the original project.
- `struct-should-serialize` holds only the change, so it can be offered to the original project.
- `hantera` adds the packaging.

## Moving to a newer version

Rebase `struct-should-serialize` on the new release tag and `hantera` on that. Then change the version in `src/version.json`, the `protobuf-net.Core` version in `src/protobuf-net/protobuf-net.csproj` and this file.

## Building the package

```
dotnet pack src/protobuf-net/protobuf-net.csproj -c Release -o artifacts
```
