# Hantera's version of protobuf-net

This is [protobuf-net](https://github.com/protobuf-net/protobuf-net) 3.4.68 with one change, published as `Hantera.protobuf-net`. It is not made or endorsed by the protobuf-net authors. The license is the same: [Apache 2.0](Licence.txt).

## Changes

- **`[ProtoShouldSerialize(name)]`** on a struct or class names one of its public bool properties or parameterless methods, which decides whether a member that holds the type is written. Without it, a struct is always written, if only as an empty message. The data is still ordinary protobuf. Changed files: `Meta/ValueMember.cs` and the new `ProtoShouldSerializeAttribute.cs` in `src/protobuf-net`.

`protobuf-net.Core` is unchanged, so the package uses the official one.

## Branches

- `main` follows the original project.
- `should-serialize-attribute` offers the change to the original project. There the attribute is in `protobuf-net.Core`, and the source generator supports it too.
- `hantera` is what the package is built from.

## Moving to a newer version

Rebase `hantera` on the new release tag. Then change the version in `src/version.json`, the `protobuf-net.Core` version in `src/protobuf-net/protobuf-net.csproj` and this file.

## Building the package

```
dotnet pack src/protobuf-net/protobuf-net.csproj -c Release -o artifacts
```
