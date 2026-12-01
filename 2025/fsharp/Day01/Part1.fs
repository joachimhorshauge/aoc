module Day01.Part1

let parse_input (input: string) =
    input.Trim().Split "\n"
    |> Seq.map (fun line ->
        if line.StartsWith "L" then
            -(int (line.Trim 'L'))
        else
            int (line.Trim 'R'))


let wrap x = (x % 100 + 100) % 100

let part1 (input: string) =
    parse_input input
    |> Seq.scan (fun pos dial -> wrap (pos + dial)) 50
    |> Seq.filter ((=) 0)
    |> Seq.length
