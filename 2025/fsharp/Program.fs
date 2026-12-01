// Usage:
//   aoc [-day N] [-part 1|2] [-input FILE]   solve (defaults: latest day, both parts, DayXX/input.txt)
//   aoc test [N]                             run example tests for day N, or every day
module Program

open System
open System.Diagnostics
open System.IO
open AoC
open Days

let fatal (msg: string) : 'a =
    eprintfn "error: %s" msg
    exit 1

let num (s: string) =
    match Int32.TryParse s with
    | true, n -> n
    | _ -> fatal $"not a number: {s}"

type Opts =
    { DayNum: int
      PartNum: int
      Input: string option }

let rec parseOpts args opts =
    match args with
    | [] -> opts
    | "-day" :: n :: rest -> parseOpts rest { opts with DayNum = num n }
    | "-part" :: n :: rest -> parseOpts rest { opts with PartNum = num n }
    | "-input" :: f :: rest -> parseOpts rest { opts with Input = Some f }
    | a :: _ -> fatal $"unknown argument: {a}"

let dayDir (d: int) = sprintf "Day%02d" d

let lookupDay d =
    match Map.tryFind d days with
    | Some sol -> sol
    | None -> fatal $"day {d} not found; run 'just new {d}'"

let duration (t: TimeSpan) =
    if t.TotalMilliseconds < 1.0 then sprintf "%.1fµs" (t.TotalMilliseconds * 1000.0)
    elif t.TotalSeconds < 1.0 then sprintf "%.3fms" t.TotalMilliseconds
    else sprintf "%.3fs" t.TotalSeconds

let run d p (f: string -> string) input =
    let sw = Stopwatch.StartNew()
    let ans = f input
    sw.Stop()
    printfn "Day %02d Part %d: %s  (%s)" d p ans (duration sw.Elapsed)

let solve args =
    let opts = parseOpts args { DayNum = 0; PartNum = 0; Input = None }
    let d = if opts.DayNum = 0 then days |> Map.keys |> Seq.max else opts.DayNum
    let sol = lookupDay d
    let input = File.ReadAllText(defaultArg opts.Input (dayDir d + "/input.txt"))

    if opts.PartNum = 0 || opts.PartNum = 1 then
        run d 1 sol.RunPart1 input

    if opts.PartNum = 0 || opts.PartNum = 2 then
        run d 2 sol.RunPart2 input

    0

let runTests args =
    let selected =
        match args with
        | [] -> Map.toList days
        | [ n ] ->
            let d = num n
            [ d, lookupDay d ]
        | _ -> fatal "usage: aoc test [day]"

    let results =
        [ for d, sol in selected do
              for t in sol.Tests do
                  let input = File.ReadAllText t.File

                  if String.IsNullOrWhiteSpace input then
                      printfn "SKIP Day %02d %s: %s is empty; paste the example in" d t.Name t.File
                      yield true
                  else
                      match t.Check input with
                      | Ok() ->
                          printfn "PASS Day %02d %s" d t.Name
                          yield true
                      | Error msg ->
                          printfn "FAIL Day %02d %s" d msg
                          yield false ]

    if List.forall id results then 0 else 1

[<EntryPoint>]
let main argv =
    if Map.isEmpty days then
        fatal "no days yet; run 'just new <day>'"

    match List.ofArray argv with
    | "test" :: rest -> runTests rest
    | args -> solve args
