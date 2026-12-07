module Day03.Part2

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


let part2 (input: string) =
    let trees =
        parseGrid input
        |> Map.filter (fun _ cell -> cell = Tree)
        |> Map.keys
        |> Set.ofSeq

    let isTree pos = Set.contains pos trees

    let formsSquare (a, b) =
        let (ax, ay), (bx, by) = a, b
        let dx, dy = bx - ax, by - ay
        a <> b && isTree (bx - dy, by + dx) && isTree (ax - dy, ay + dx)

    let count = Seq.allPairs trees trees |> Seq.filter formsSquare |> Seq.length

    count / 4
