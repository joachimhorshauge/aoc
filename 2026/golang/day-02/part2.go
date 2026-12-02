package day02

import "strings"

func Part2(input string) any {
	return len(strings.TrimSpace(input))*6 - 5
}
