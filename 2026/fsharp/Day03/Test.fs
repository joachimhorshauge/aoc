module Day03.Test

open AoC

let tests =
    [
        expect "Part1" "Day03/example1.txt" Part1.part1 2
        expect "Part2" "Day03/example2.txt" Part2.part2 6
    ]
