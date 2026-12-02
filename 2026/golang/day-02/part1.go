package day02

import (
	"fmt"
	"strings"
)

type Instruction struct {
	Color    string
	CyclePos int
}

func (from Instruction) Step(to Instruction) int {
	if from.CyclePos == to.CyclePos {
		return 6
	} else {
		return (to.CyclePos-from.CyclePos+5)%6 + 1
	}
}

func NewInstruction(r rune) (Instruction, error) {
	switch r {
	case 'r':
		return Instruction{
			Color:    "Red",
			CyclePos: 0,
		}, nil
	case 'o':
		return Instruction{
			Color:    "Orange",
			CyclePos: 1,
		}, nil
	case 'y':
		return Instruction{
			Color:    "Yellow",
			CyclePos: 2,
		}, nil
	case 'g':
		return Instruction{
			Color:    "Green",
			CyclePos: 3,
		}, nil
	case 'b':
		return Instruction{
			Color:    "Blue",
			CyclePos: 4,
		}, nil
	case 'v':
		return Instruction{
			Color:    "Violet",
			CyclePos: 5,
		}, nil
	}
	return Instruction{}, fmt.Errorf("unknown instruction rune. rune=%v", r)
}

func parseInput(input string) []Instruction {
	line := strings.TrimSpace(input)
	instructions := make([]Instruction, len(line))

	var err error
	for i, r := range line {
		instructions[i], err = NewInstruction(r)
		if err != nil {
			panic(err)
		}
	}
	return instructions
}

func Part1(input string) any {
	instructions := parseInput(input)
	count := 0
	for i, instruction := range instructions {
		if i == 0 {
			count += Instruction{Color: "Red", CyclePos: 0}.Step(instruction)
			continue
		}
		count += instructions[i-1].Step(instruction)
	}

	return count
}
