# examples
in this directory you can find usage examples of Zuh. most examples implement a schema for a food item that needs properties in various levels of detail.

## directory

| example | description                                                                                                                                             |
|:--------|:--------------------------------------------------------------------------------------------------------------------------------------------------------|
| [basic-schema](./basic-schema) | extremely simple food item; only needs a name and description                                                                                           |
| [nested-schema](./nested-schema) | adds a nested schema for descriptions based on some item rarity stat                                                                                    |
| [sum-keys](./sum-keys) | uses sums to add different reactions for characters without copy/pasting the BeforeEatReaction and AfterEatReaction template for each character         |
| [functions](./functions) | uses functions to do a similar thing as above, but it passes all the specific moods of a character as an argument into a function to avoid duplication  |
| [complex](./complex) | combined example of everything above, based on the project that inspired this DSL at all                                                                |
| [importing](./importing) | demonstrates that schemas (and sums but that's not included) can be imported from other files easily                                                    |
| [documentation](./documentation) | demonstrates that syntactic elements can be documented with trivia (comments and multiline comments) and that the trivia can be emitted into the output |

## running
> [!NOTE]
> note that the below examples only work if the Zuh CLI is installed and accessible by whatever shell you're using.

to transpile a .zuh file called thing.zuh into a JSON schema called output.json, run the following command:
```bash
zuh -o output.json thing.zuh
```

to target something other than json, pass the new target into the ``-e`` (or ``--emitter``) option:
```bash
zuh -e otherthingnotimplementedyet -o output.ts thing.zuh
```

## contributing an example
feel free to make a pull request with an example or two; these are very minimal right now, and they could probably be documented better. this is my first time making something like this, so i would really appreciate the help.