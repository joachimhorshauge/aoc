module Day01.Test

open AoC

let tests =
    [
        expect "Part1" "Day01/example1.txt" Part1.part1 186276
        expect "Part2" "Day01/example2.txt" Part2.part2 193050
    ]
