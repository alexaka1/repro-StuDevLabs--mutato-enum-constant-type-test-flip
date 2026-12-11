# Mutato: `x is Kind.A` is flipped to a type test, `x is not Kind`

`Lib/Scores.cs` has four one-line methods of the form `x is <constant> ? 2 : 1`. Each test in `Lib.Tests` passes a
value that does not match, so it expects `1`. A real `is` → `is not` flip returns `2` for that value, and the test
kills it.

| Method        | Operand  | Condition         | Mutato 0.9.3 `Pattern` mutant  | Verdict  |
|---------------|----------|-------------------|--------------------------------|----------|
| `Score`       | `Kind`   | `kind is Kind.A`  | none                           |          |
| `ScoreMaybe`  | `Kind?`  | `kind is Kind.A`  | `not global::Lib.Kind`         | Survived |
| `ScoreNumber` | `int?`   | `n is 1`          | `not 1` (control)              | Killed   |
| `ScoreObject` | `object` | `o is Kind.A`     | `not global::Lib.Kind`         | Survived |

`ScoreMaybe`'s mutant means `kind is null`, and `ScoreObject`'s means "`o` is not a boxed `Kind`". Neither negates the
condition, and the test that would kill a real negation lets both survive.

Requires .NET SDK 10.0.404 (`global.json`).

```sh
dotnet test   # 4 tests pass

dnx -y dotnet-mutato@0.9.3 -- --project Lib/Lib.csproj --test-project Lib.Tests/Lib.Tests.csproj --plain --no-history --json .mutato/report.json
jq -c '.files[].mutants[] | {line: .location.start.line, mutatorName, replacement, status}' .mutato/report.json
```

The mutated source is in `Lib/obj/mutato/Debug/net10.0/mutants/Scores.cs`.
