module Day02.Test

open AoC

let tests =
    [
        expect "Part1" "Day02/example1.txt" Part1.part1 16
        expect "Part2" "Day02/example2.txt" Part2.part2 103
    ]
