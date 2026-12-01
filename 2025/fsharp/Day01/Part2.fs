module Day01.Part2

type Rotation =
    | Left of int
    | Right of int

let parse_input (input: string) =
    input.Trim().Split "\n"
    |> Seq.map (fun line ->
        if line.StartsWith "L" then
            Left(int (line.Trim 'L'))
        else
            Right(int (line.Trim 'R')))

let wrap x = (x % 100 + 100) % 100

let part2 (input: string) =
    parse_input input
    |> Seq.fold
        (fun (acc, pos) rotation ->
            match rotation with
            | Right r -> acc + (pos + r) / 100, wrap (pos + r)
            | Left l -> acc + (wrap (100 - pos) + l) / 100, wrap (pos - l))
        (0, 50)
    |> fst
