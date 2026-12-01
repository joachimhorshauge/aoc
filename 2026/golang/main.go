package main

import (
	"flag"
	"fmt"
	"os"
	"sort"
	"time"
)

type solution struct {
	part1 func(string) any
	part2 func(string) any
}

func main() {
	day := flag.Int("day", 0, "day to run (1-12); defaults to the latest day")
	part := flag.Int("part", 0, "part to run (1 or 2); 0 runs both")
	inputPath := flag.String("input", "", "input file; defaults to day-XX/input.txt")
	flag.Parse()

	if len(days) == 0 {
		fatal("no days yet; run 'just new <day>'")
	}
	if *day == 0 {
		*day = latestDay()
	}
	sol, ok := days[*day]
	if !ok {
		fatal("day %d not found; run 'just new %d'", *day, *day)
	}

	path := *inputPath
	if path == "" {
		path = fmt.Sprintf("day-%02d/input.txt", *day)
	}
	data, err := os.ReadFile(path)
	if err != nil {
		fatal("reading input: %v", err)
	}
	input := string(data)

	if *part == 0 || *part == 1 {
		run(*day, 1, sol.part1, input)
	}
	if *part == 0 || *part == 2 {
		run(*day, 2, sol.part2, input)
	}
}

func run(day, part int, fn func(string) any, input string) {
	start := time.Now()
	answer := fn(input)
	fmt.Printf("Day %02d Part %d: %v  (%s)\n", day, part, answer, time.Since(start))
}

func latestDay() int {
	keys := make([]int, 0, len(days))
	for d := range days {
		keys = append(keys, d)
	}
	sort.Ints(keys)
	return keys[len(keys)-1]
}

func fatal(format string, args ...any) {
	fmt.Fprintf(os.Stderr, "error: "+format+"\n", args...)
	os.Exit(1)
}
