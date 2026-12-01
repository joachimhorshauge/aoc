package day01

import (
	"fmt"
	"os"
	"strings"
	"testing"
)

func TestPart1(t *testing.T) {
	want := 186276

	data, _ := os.ReadFile("example1.txt")
	if strings.TrimSpace(string(data)) == "" {
		t.Skip("example1.txt is empty; paste the example in")
	}
	if got := Part1(string(data)); fmt.Sprint(got) != fmt.Sprint(want) {
		t.Errorf("Part1(example1.txt) = %v, want %v", got, want)
	}
}
