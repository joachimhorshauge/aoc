module Day01.Part2

let part2 (input: string) =
    input.Trim().Split '\n'
    |> Array.map (fun line -> int64 (line.Trim()))
    |> Seq.countBy id
    |> Seq.sortBy (fun (x, c) -> c, x)
    |> Seq.truncate 3
    |> Seq.fold (fun acc (x, _) -> acc * x) 1L
