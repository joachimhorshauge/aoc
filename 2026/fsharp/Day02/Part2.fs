module Day02.Part2

type Instruction =
    | Red of int
    | Orange of int
    | Yellow of int
    | Green of int
    | Blue of int
    | Violet of int

let toInstruction c =
    match c with
    | 'r' -> Red 0
    | 'o' -> Orange 1
    | 'y' -> Yellow 2
    | 'g' -> Green 3
    | 'b' -> Blue 4
    | 'v' -> Violet 5
    | _ -> failwithf "Unexpected character %A" c

let parse_input (input: string) =
    input.Trim() |> Seq.map toInstruction |> List.ofSeq

let part2 (input: string) =
    (parse_input input |> List.length) * 6 - 5
