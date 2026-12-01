# SPITBOL manual excerpts: FENCE, ABORT and conditional assignment

Short quotations, for reference, from:

> *MACRO SPITBOL: The High-Performance SNOBOL4 Language*, manual text by Mark B. Emmer and Edward K. Quillen, with additional material by Robert B. K. Dewar. Revised September 2000. © 1989, 2000 Robert B. K. Dewar and Catspaw, Inc. All rights reserved.

The full manual is published by the SPITBOL project at <https://github.com/spitbol/spitbol-docs> (`spitbol-manual-v3.7.pdf`). Page numbers are the printed page numbers. Line breaks and hyphenation have been joined; the quoted wording is unchanged.

## FENCE(P): the fenced-pattern function (Chapter 19, "SPITBOL Functions", p. 222)

> **FENCE** Generate fenced pattern
>
> FENCE(pattern)
>
> The argument must be a pattern. The function returns a pattern value which is the same as the given pattern, except that alternatives within the pattern are only seen by the scanner when it is moving forward. Pattern backup will always pass through FENCE(). Note that backup through FENCE() does not cause the match to abort, as does the &FENCE pattern; it is that alternatives within the fenced pattern are not examined when the scanner is backing up.
>
> For example, this pattern will match a string of text up to the next comma, or where there is no comma, to the end of the string. The text is put in STR, and the match will succeed only if STR is non-null.
>
> `P = FENCE(BREAK(',') | REM) $ STR *DIFFER(STR)`
>
> Without the FENCE, failure of the DIFFER(STR) would cause the scanner to try the REM alternative regardless of whether or not a comma is found.

## FENCE(P), short description (Chapter 9, "Advanced Topics", p. 127)

> **FENCE(P)** Given a pattern argument P, FENCE(P) is a same pattern except alternatives within P are only visible when the pattern matcher is moving forward through the pattern. If a subsequent pattern element forces the scanner to back up, alternatives within P are not examined.

## FENCE: the pattern (Chapter 9, "Advanced Topics", p. 125)

> **FENCE** Prevent match retries
>
> Pattern FENCE matches the null string and has no effect when the pattern matcher is moving left to right in a pattern. However, if the pattern matcher is backing up to try other alternatives, and encounters FENCE, the match fails.

## ABORT (Chapter 9, "Advanced Topics", pp. 124–125)

> **ABORT** End pattern match
>
> The ABORT pattern causes immediate failure of the entire pattern match, without seeking other alternatives.

> Note the difference between ABORT and FAIL. ABORT stops all pattern matching, while FAIL tells the system to back up and try other alternatives or other subject starting positions.

## Conditional assignment (Chapter 6, "Pattern Matching", p. 62)

> The binary operator conditional assignment assigns the matching subject substring to a variable. The operator is called conditional, because assignment occurs only if the pattern match is successful. Its graphic symbol is a period (.).

> Conditional assignment may appear at any level of pattern nesting, and may include other conditional assignments within its embrace.
