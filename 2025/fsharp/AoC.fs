/// Shared helpers for every day: answer rendering and example tests.
module AoC

/// An example test: run on the contents of File, compare to the expected answer.
type Test =
    { Name: string
      File: string
      Check: string -> Result<unit, string> }

/// One day's solutions, wired up in the generated Days.fs.
type Day =
    { RunPart1: string -> string
      RunPart2: string -> string
      Tests: Test list }

/// Render any answer as text.
let inline answer x = string x

/// expect "Part1" "Day01/example1.txt" Part1.part1 want
let expect name file (f: string -> 'a) (want: 'b) : Test =
    { Name = name
      File = file
      Check =
        fun input ->
            let got = string (f input)
            let want = string want

            if got = want then
                Ok()
            else
                Error(sprintf "%s(%s) = %s, want %s" name file got want) }
