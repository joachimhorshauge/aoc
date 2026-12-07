package day03

import (
	"strings"
)

type pos struct {
	x int
	y int
}

func parseGrid(input string) (map[pos]bool, int, int) {
	lines := strings.Split(strings.TrimSpace(input), "\n")
	grid := make(map[pos]bool, 0)
	for i, row := range lines {
		for j, c := range row {
			grid[pos{j, i}] = c == '#'
		}
	}
	return grid, len(lines), len(lines[0])
}

func Part1(input string) any {
	grid, rCount, cCount := parseGrid(input)
	count := 0

	for i := range rCount {
		for j := range cCount {
			if !grid[pos{j, i}] {
				continue
			}

			maxSquareSize := min(rCount-i, cCount-j)
			for k := range maxSquareSize - 1 {
				if (grid[pos{j, i + k + 1}] && grid[pos{j + k + 1, i + k + 1}] && grid[pos{j + k + 1, i}]) {
					count += 1
				}
			}
		}
	}

	return count
}
