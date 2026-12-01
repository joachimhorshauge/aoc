package day__DAY__

import (
	"fmt"
	"os"
	"strings"
	"testing"
)

func TestPart2(t *testing.T) {
	want := 0

	data, _ := os.ReadFile("example2.txt")
	if strings.TrimSpace(string(data)) == "" {
		t.Skip("example2.txt is empty; paste the example in")
	}
	if got := Part2(string(data)); fmt.Sprint(got) != fmt.Sprint(want) {
		t.Errorf("Part2(example2) = %v, want %v", got, want)
	}
}
