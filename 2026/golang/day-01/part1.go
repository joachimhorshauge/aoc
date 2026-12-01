package day01

import (
	"cmp"
	"slices"
	"strconv"
	"strings"
)

type entry struct {
	n     int64
	count int
}

func Part1(input string) any {
	lines := strings.Split(strings.TrimSpace(input), "\n")
	kvps := make(map[int64]int, 0)

	for _, line := range lines {
		num, _ := strconv.ParseInt(strings.TrimSpace(line), 10, 64)
		kvps[num] += 1
	}

	entries := make([]entry, 0, len(kvps))
	for n, c := range kvps {
		entries = append(entries, entry{
			n:     n,
			count: c,
		})
	}

	slices.SortFunc(entries, func(a, b entry) int {
		if c := cmp.Compare(b.count, a.count); c != 0 {
			return c
		}
		return cmp.Compare(a.n, b.n)
	})

	product := int64(1)
	for _, num := range entries[:3] {
		product *= num.n
	}

	return product
}
