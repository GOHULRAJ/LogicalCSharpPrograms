````markdown
# C# String Programming Interview Practice

This README contains frequently asked **String programming questions** for C#/.NET interviews. It is designed for interview preparation for companies like TCS, Cognizant, HCLTech, Capgemini, Accenture, Virtusa, Hexaware, UST, Zoho, Freshworks, Maveric Systems, Prodapt, and other product/service-based companies.

> **Note:** This document intentionally contains **only problem statements, sample inputs, expected outputs, use cases, and edge cases**. No solutions are provided.

---

# Table of Contents

1. Reverse a String  - Completed
2. Reverse Each Word in a Sentence
3. Check Palindrome String
4. Count Vowels and Consonants
5. Remove Duplicate Characters
6. First Non-Repeating Character
7. First Repeating Character
8. Count Frequency of Each Character
9. Remove White Spaces
10. Reverse Words Without Changing Word Order
11. Reverse Sentence
12. Find Longest Word
13. Find Shortest Word
14. Check Anagram
15. Check Rotation of String
16. Compress String
17. Remove Special Characters
18. Toggle Case
19. Convert Uppercase to Lowercase
20. Count Words

---

# 1. Reverse a String

## Problem Statement

Write a program to reverse the given string.

### Example 1

Input

```
Hello
```

Output

```
olleH
```

### Example 2

Input

```
DotNet
```

Output

```
teNtoD
```

### Edge Cases

- Empty string
- Single character
- Null input
- String with spaces
- String with Unicode characters

---

# 2. Reverse Each Word in a Sentence

## Problem Statement

Reverse every word while preserving the original word order.

### Example 1

Input

```
Hello World
```

Output

```
olleH dlroW
```

### Example 2

Input

```
I Love CSharp
```

Output

```
I evoL prahSC
```

### Edge Cases

- Multiple spaces
- Leading/trailing spaces
- Single word
- Empty sentence

---

# 3. Check Palindrome String

## Problem Statement

Determine whether a string is a palindrome.

### Example 1

Input

```
madam
```

Output

```
Palindrome
```

### Example 2

Input

```
hello
```

Output

```
Not Palindrome
```

### Edge Cases

- Empty string
- Single character
- Mixed case
- Ignore spaces (optional)
- Ignore special characters (optional)

---

# 4. Count Vowels and Consonants

## Problem Statement

Count the number of vowels and consonants in the given string.

### Example

Input

```
Programming
```

Output

```
Vowels : 3
Consonants : 8
```

### Edge Cases

- Numbers
- Symbols
- Spaces
- Uppercase letters
- Empty string

---

# 5. Remove Duplicate Characters

## Problem Statement

Remove duplicate characters while preserving the first occurrence.

### Example

Input

```
programming
```

Output

```
progamin
```

### Edge Cases

- All duplicate characters
- No duplicates
- Empty string

---

# 6. First Non-Repeating Character

## Problem Statement

Find the first character that appears only once.

### Example

Input

```
swiss
```

Output

```
w
```

### Edge Cases

- All repeated
- Empty string
- One character

---

# 7. First Repeating Character

## Problem Statement

Find the first repeating character.

### Example

Input

```
programming
```

Output

```
r
```

### Edge Cases

- No repeating characters
- Empty string

---

# 8. Count Frequency of Each Character

## Problem Statement

Display the occurrence count of every character.

### Example

Input

```
banana
```

Output

```
b : 1
a : 3
n : 2
```

### Edge Cases

- Empty string
- Case sensitivity
- Spaces

---

# 9. Remove White Spaces

## Problem Statement

Remove every whitespace from the string.

### Example

Input

```
Hello World CSharp
```

Output

```
HelloWorldCSharp
```

### Edge Cases

- Tabs
- Multiple spaces
- Empty string

---

# 10. Reverse Words Without Changing Word Order

## Problem Statement

Reverse every word while keeping the original sentence structure.

### Example

Input

```
Welcome To Chennai
```

Output

```
emocleW oT iannehC
```

### Edge Cases

- Multiple spaces
- Single word

---

# 11. Reverse Sentence

## Problem Statement

Reverse the order of words.

### Example

Input

```
I Love CSharp
```

Output

```
CSharp Love I
```

### Edge Cases

- Single word
- Multiple spaces

---

# 12. Find Longest Word

## Problem Statement

Find the longest word in a sentence.

### Example

Input

```
I love programming language
```

Output

```
programming
```

### Edge Cases

- Multiple longest words
- Empty string

---

# 13. Find Shortest Word

## Problem Statement

Find the shortest word.

### Example

Input

```
I love programming language
```

Output

```
I
```

### Edge Cases

- Multiple shortest words
- Empty sentence

---

# 14. Check Anagram

## Problem Statement

Determine whether two strings are anagrams.

### Example 1

Input

```
listen
silent
```

Output

```
Anagram
```

### Example 2

Input

```
apple
hello
```

Output

```
Not Anagram
```

### Edge Cases

- Ignore case
- Ignore spaces
- Empty strings

---

# 15. Check Rotation of String

## Problem Statement

Check whether one string is a rotation of another.

### Example 1

Input

```
ABCD
CDAB
```

Output

```
Rotation
```

### Example 2

Input

```
ABCD
ACBD
```

Output

```
Not Rotation
```

### Edge Cases

- Same strings
- Empty strings
- Different lengths

---

# 16. Compress String

## Problem Statement

Compress consecutive repeating characters.

### Example

Input

```
aaabbcccc
```

Output

```
a3b2c4
```

### Edge Cases

- No repeated characters
- Single character
- Empty string

---

# 17. Remove Special Characters

## Problem Statement

Remove every special character while keeping alphabets and numbers.

### Example

Input

```
Hello@123#
```

Output

```
Hello123
```

### Edge Cases

- Only symbols
- Empty string
- Unicode symbols

---

# 18. Toggle Case

## Problem Statement

Convert uppercase letters to lowercase and lowercase letters to uppercase.

### Example

Input

```
HelloWorld
```

Output

```
hELLOwORLD
```

### Edge Cases

- Numbers
- Symbols
- Empty string

---

# 19. Convert Uppercase to Lowercase

## Problem Statement

Convert every uppercase letter into lowercase.

### Example

Input

```
HELLO WORLD
```

Output

```
hello world
```

### Edge Cases

- Already lowercase
- Numbers
- Empty string

---

# 20. Count Words

## Problem Statement

Count the number of words in a sentence.

### Example

Input

```
Welcome to CSharp Programming
```

Output

```
4
```

### Edge Cases

- Multiple spaces
- Leading spaces
- Empty string
- Tabs

---

# Interview Expectations

For every program, try to solve using multiple approaches:

- Using loops
- Using built-in string methods
- Using LINQ (where applicable)
- Using collections (Dictionary, HashSet, List)
- Using StringBuilder
- Optimized approach with minimum time complexity

---

# Complexity Analysis

While solving each problem, identify:

- Time Complexity
- Space Complexity
- Best Case
- Worst Case
- Possible Optimizations

---

# Interview Tips

Before considering a solution complete, ensure that it:

- Handles null values
- Handles empty strings
- Works with uppercase and lowercase inputs
- Handles leading/trailing spaces
- Works efficiently for large inputs
- Uses meaningful variable names
- Follows clean coding principles

---

# Recommended Practice Order

| Day | Topics |
|------|--------|
| Day 1 | Reverse String, Palindrome, Count Words |
| Day 2 | Vowels, Remove Spaces, Toggle Case |
| Day 3 | Duplicate Characters, Character Frequency |
| Day 4 | First Repeating & Non-Repeating Character |
| Day 5 | Reverse Sentence & Reverse Words |
| Day 6 | Longest Word, Shortest Word |
| Day 7 | Anagram, Rotation, Compression |
| Day 8 | Remove Special Characters |
| Day 9 | Revision |
| Day 10 | Mock Interview Practice |

---

# Goal

Complete all 20 problems without referring to any solution. After solving each problem:

- Explain your approach aloud.
- Discuss the time and space complexity.
- Identify edge cases.
- Write clean, readable, and optimized C# code.
- Try an alternative implementation if possible.

Mastering these 20 string problems provides a strong foundation for C#/.NET technical interviews and improves problem-solving skills for more advanced coding challenges.
````
