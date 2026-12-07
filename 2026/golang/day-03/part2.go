package day03

func Part2(input string) any {
	grid, _, _ := parseGrid(input)

	count := 0
	for a := range grid {
		if !grid[a] {
			continue
		}
		for b := range grid {
			if a == b || !grid[b] {
				continue
			}
			dx, dy := b.x-a.x, b.y-a.y
			if grid[pos{b.x - dy, b.y + dx}] && grid[pos{a.x - dy, a.y + dx}] {
				count++
			}
		}
	}

	return count / 4
}
