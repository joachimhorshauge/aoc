module Day03.Part1

type Cell =
    | Tree
    | Empty

let parseCell (c: char) : Cell =
    match c with
    | '#' -> Tree
    | '.' -> Empty
    | other -> failwithf "Unexpected character '%c'" other

let parseGrid (input: string) : Map<int * int, Cell> =
    input.Trim().Split '\n'
    |> Seq.mapi (fun row line -> line |> Seq.mapi (fun col c -> (row, col), parseCell c))
    |> Seq.concat
    |> Map.ofSeq


let part1 (input: string) =
    let grid = parseGrid input
    let rows = (grid.Keys |> Seq.map fst |> Seq.max) + 1
    let cols = (grid.Keys |> Seq.map snd |> Seq.max) + 1

    let isTree (pos: int * int) : bool =
        match Map.tryFind pos grid with
        | Some Tree -> true
        | Some Empty -> false
        | _ -> failwithf "Unexpected cell"

    let squaresFrom (r, c) =
        [ 1 .. min (rows - 1 - r) (cols - c - 1) ]
        |> List.filter (fun s -> isTree (r, c + s) && isTree (r + s, c) && isTree (r + s, c + s))
        |> List.length

    grid
    |> Map.filter (fun _ cell -> cell = Tree)
    |> Map.keys
    |> Seq.sumBy squaresFrom
