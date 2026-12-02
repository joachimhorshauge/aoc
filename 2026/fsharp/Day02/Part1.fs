module Day02.Part1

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


let value instruction =
    match instruction with
    | Red n
    | Orange n
    | Yellow n
    | Green n
    | Blue n
    | Violet n -> n

let steps current next =
    (value next - value current + 5) % 6 + 1

let rec sumDiffs acc instructions =
    match instructions with
    | current :: (next :: _ as rest) -> sumDiffs (acc + steps current next) rest
    | _ -> acc

let part1 (input: string) =
    Red 0 :: parse_input input |> sumDiffs 0
