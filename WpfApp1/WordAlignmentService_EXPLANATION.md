# Подробное объяснение WordAlignmentService

## Содержание
1. [Обзор и назначение](#обзор-и-назначение)
2. [ExtractWordsWithPositions - Извлечение слов с позициями](#extractwordswithpositions)
3. [SplitIntoSentences - Разбиение на предложения](#splitintosentences)
4. [AlignWords - Базовый алгоритм сопоставления](#alignwords)
5. [AlignWordsInSentence - Сопоставление в предложении](#alignwordsinsentence)
6. [AlignWordsByFrequency - Сопоставление по частоте](#alignwordsbyfrequency)
7. [AlignWordsAdvanced - Улучшенный алгоритм](#alignwordsadvanced)
8. [AlignWordsInSentenceImproved - Улучшенное сопоставление в предложении](#alignwordsinsentenceimproved)
9. [AlignWordsByContext - Сопоставление по контексту](#alignwordsbycontext)
10. [Примеры работы алгоритмов](#примеры-работы-алгоритмов)

---

## Обзор и назначение

**WordAlignmentService** - это сервис, который решает задачу **выравнивания слов** (word alignment) между оригинальным английским текстом и его русским переводом.

### Что такое выравнивание слов?

Выравнивание слов - это процесс определения, какое английское слово соответствует какому русскому слову в переведенном тексте.

**Пример:**
```
Оригинал:    "Hello beautiful world"
Перевод:     "Привет красивый мир"

Выравнивание:
"hello"     → "привет"
"beautiful" → "красивый"
"world"     → "мир"
```

### Зачем это нужно?

1. **Обучение системы** - система учится переводить, сопоставляя слова из пар текстов
2. **Построение словаря** - создается база данных пар слов для последующего перевода
3. **Улучшение качества** - чем точнее сопоставление, тем лучше работает перевод

### Основные методы:

- `ExtractWordsWithPositions` - извлекает слова с их позициями в тексте
- `SplitIntoSentences` - разбивает текст на предложения
- `AlignWords` - базовый алгоритм сопоставления
- `AlignWordsAdvanced` - улучшенный алгоритм (основной)
- `AlignWordsInSentenceImproved` - точное сопоставление в предложении
- `AlignWordsByContext` - сопоставление по частоте и контексту

---

## ExtractWordsWithPositions

### Код:

```csharp
private List<(string word, int position)> ExtractWordsWithPositions(string text)
{
    var words = new List<(string word, int position)>();
    var matches = Regex.Matches(text, @"\b\w+\b");
    
    foreach (Match match in matches)
    {
        words.Add((match.Value.ToLower(), match.Index));
    }
    
    return words;
}
```

### Что делает:

Извлекает все слова из текста и сохраняет их позицию (индекс начала слова).

### Пошаговое объяснение:

1. **`Regex.Matches(text, @"\b\w+\b")`** - находит все слова в тексте
   - `\b` - граница слова (начало или конец)
   - `\w+` - одно или более букв/цифр
   - `\b` - граница слова (конец)

2. **`match.Value.ToLower()`** - берет найденное слово и переводит в нижний регистр
   - "Hello" → "hello"
   - "WORLD" → "world"

3. **`match.Index`** - позиция слова в тексте (индекс первого символа)

4. **Возвращает список кортежей** - каждый кортеж содержит слово и его позицию

### Примеры:

#### Пример 1: Простой текст

```csharp
string text = "Hello world";

var result = ExtractWordsWithPositions(text);
// Результат:
// [
//   ("hello", 0),   // "Hello" начинается с позиции 0
//   ("world", 6)    // "world" начинается с позиции 6 (после пробела)
// ]
```

**Визуализация:**
```
Позиция:  0    1    2    3    4    5    6    7    8    9    10
Текст:    H    e    l    l    o         w    o    r    l    d
          ^                    ^         ^
          |                    |         |
       "hello" (0)          пробел    "world" (6)
```

#### Пример 2: Текст со знаками препинания

```csharp
string text = "Hello, beautiful world!";

var result = ExtractWordsWithPositions(text);
// Результат:
// [
//   ("hello", 0),      // "Hello" - позиция 0
//   ("beautiful", 7),   // "beautiful" - позиция 7 (после ", ")
//   ("world", 17)       // "world" - позиция 17
// ]
```

**Визуализация:**
```
Позиция:  0    1    2    3    4    5    6    7    8    9    10   11   12   13   14   15   16   17   18   19   20   21
Текст:    H    e    l    l    o    ,         b    e    a    u    t    i    f    u    l         w    o    r    l    d    !
          ^                    ^              ^                                                                    ^
          |                    |              |                                                                    |
       "hello" (0)          ", "          "beautiful" (7)                                                      "world" (17)
```

#### Пример 3: Пустой текст

```csharp
string text = "";

var result = ExtractWordsWithPositions(text);
// Результат: [] (пустой список)
```

#### Пример 4: Текст только со знаками препинания

```csharp
string text = "!!!";

var result = ExtractWordsWithPositions(text);
// Результат: [] (нет слов, только знаки препинания)
```

### Зачем нужна позиция?

Позиция используется для:
1. **Сопоставления по относительной позиции** - слова в похожих позициях часто соответствуют друг другу
2. **Визуализации** - можно показать, где находится слово
3. **Восстановления структуры** - можно восстановить оригинальный текст с пробелами

---

## SplitIntoSentences

### Код:

```csharp
private List<string> SplitIntoSentences(string text)
{
    var sentences = Regex.Split(text, @"[.!?]+\s*")
        .Where(s => !string.IsNullOrWhiteSpace(s))
        .Select(s => s.Trim())
        .ToList();
    
    return sentences;
}
```

### Что делает:

Разбивает текст на предложения по знакам препинания (точка, восклицательный знак, вопросительный знак).

### Пошаговое объяснение:

1. **`Regex.Split(text, @"[.!?]+\s*")`** - разбивает текст по разделителям
   - `[.!?]+` - один или более знаков препинания (. ! ?)
   - `\s*` - ноль или более пробелов после знака препинания

2. **`.Where(s => !string.IsNullOrWhiteSpace(s))`** - фильтрует пустые строки
   - Удаляет пустые элементы, которые могут появиться

3. **`.Select(s => s.Trim())`** - убирает пробелы в начале и конце каждого предложения

4. **`.ToList()`** - преобразует в список

### Примеры:

#### Пример 1: Простые предложения

```csharp
string text = "Hello world. How are you? I am fine!";

var result = SplitIntoSentences(text);
// Результат:
// [
//   "Hello world",
//   "How are you",
//   "I am fine"
// ]
```

**Процесс разбиения:**
```
Исходный текст: "Hello world. How are you? I am fine!"
                    ^            ^            ^
                    |            |            |
              разделитель   разделитель  разделитель

После Split:
[
  "Hello world",    // до первой точки
  "How are you",    // между точкой и вопросительным знаком
  "I am fine"       // между вопросительным знаком и восклицательным
]
```

#### Пример 2: Множественные знаки препинания

```csharp
string text = "Hello!!! How are you??? Fine...";

var result = SplitIntoSentences(text);
// Результат:
// [
//   "Hello",
//   "How are you",
//   "Fine"
// ]
```

**Объяснение:**
- `[.!?]+` находит один или более знаков подряд
- `!!!` - это один разделитель
- `???` - это один разделитель
- `...` - это один разделитель

#### Пример 3: Текст без знаков препинания

```csharp
string text = "Hello world how are you";

var result = SplitIntoSentences(text);
// Результат:
// [
//   "Hello world how are you"  // весь текст как одно предложение
// ]
```

#### Пример 4: Пустой текст

```csharp
string text = "";

var result = SplitIntoSentences(text);
// Результат: [] (пустой список)
```

#### Пример 5: Текст только со знаками препинания

```csharp
string text = "...!!!???";

var result = SplitIntoSentences(text);
// Результат: [] (нет текста, только разделители)
```

### Зачем разбивать на предложения?

1. **Точность сопоставления** - в предложении слова расположены в похожем порядке
2. **Меньше ошибок** - сопоставление по предложениям точнее, чем по всему тексту
3. **Контекст** - предложение дает ограниченный контекст для сопоставления

---

## AlignWords

### Код:

```csharp
public Dictionary<string, List<string>> AlignWords(string originalText, string translatedText)
{
    var wordPairs = new Dictionary<string, List<string>>();
    
    // Разбиваем на предложения
    var originalSentences = SplitIntoSentences(originalText);
    var translatedSentences = SplitIntoSentences(translatedText);
    
    // Если количество предложений не совпадает, работаем с целым текстом
    if (originalSentences.Count != translatedSentences.Count)
    {
        return AlignWordsByFrequency(originalText, translatedText);
    }
    
    // Сопоставляем предложения
    for (int i = 0; i < Math.Min(originalSentences.Count, translatedSentences.Count); i++)
    {
        var origSent = originalSentences[i];
        var transSent = translatedSentences[i];
        
        var pairs = AlignWordsInSentence(origSent, transSent);
        
        foreach (var pair in pairs)
        {
            if (!wordPairs.ContainsKey(pair.Key))
            {
                wordPairs[pair.Key] = new List<string>();
            }
            
            if (!wordPairs[pair.Key].Contains(pair.Value))
            {
                wordPairs[pair.Key].Add(pair.Value);
            }
        }
    }
    
    return wordPairs;
}
```

### Что делает:

Базовый алгоритм сопоставления слов. Работает по предложениям, если их количество совпадает.

### Пошаговое объяснение:

1. **Разбиение на предложения** - разбиваем оба текста на предложения

2. **Проверка количества** - если количество не совпадает, используем альтернативный метод

3. **Сопоставление по предложениям** - для каждой пары предложений вызываем `AlignWordsInSentence`

4. **Объединение результатов** - собираем все пары в один словарь
   - Одно английское слово может иметь несколько переводов (список)

### Примеры:

#### Пример 1: Идеальное совпадение предложений

```csharp
string original = "Hello world. How are you?";
string translated = "Привет мир. Как дела?";

var result = AlignWords(original, translated);
// Результат:
// {
//   "hello" → ["привет"],
//   "world" → ["мир"],
//   "how" → ["как"],
//   "are" → ["дела"],
//   "you" → [] (не найдено, слишком короткое)
// }
```

**Процесс:**

1. Разбиение:
   ```
   originalSentences = ["Hello world", "How are you"]
   translatedSentences = ["Привет мир", "Как дела"]
   ```

2. Сопоставление первого предложения:
   ```
   "Hello world" ↔ "Привет мир"
   → "hello" → "привет"
   → "world" → "мир"
   ```

3. Сопоставление второго предложения:
   ```
   "How are you" ↔ "Как дела"
   → "how" → "как"
   → "are" → "дела"
   → "you" → (не найдено)
   ```

#### Пример 2: Несовпадение количества предложений

```csharp
string original = "Hello world. How are you?";
string translated = "Привет мир как дела";  // Одно предложение вместо двух

var result = AlignWords(original, translated);
// Вызывается AlignWordsByFrequency (альтернативный метод)
```

**Почему:**
- `originalSentences.Count = 2`
- `translatedSentences.Count = 1`
- Количество не совпадает → используем метод по частоте

#### Пример 3: Множественные переводы

```csharp
string original = "Hello world. Hello friend.";
string translated = "Привет мир. Здравствуй друг.";

var result = AlignWords(original, translated);
// Результат:
// {
//   "hello" → ["привет", "здравствуй"],  // Два разных перевода!
//   "world" → ["мир"],
//   "friend" → ["друг"]
// }
```

**Объяснение:**
- В первом предложении: "hello" → "привет"
- Во втором предложении: "hello" → "здравствуй"
- Система сохраняет оба варианта

---

## AlignWordsInSentence

### Код:

```csharp
private Dictionary<string, string> AlignWordsInSentence(string original, string translated)
{
    var pairs = new Dictionary<string, string>();
    
    var origWords = ExtractWordsWithPositions(original);
    var transWords = ExtractWordsWithPositions(translated);
    
    // Простой алгоритм: сопоставляем слова по позиции относительно длины предложения
    for (int i = 0; i < origWords.Count; i++)
    {
        var origWord = origWords[i];
        
        // Вычисляем относительную позицию
        double origRelativePos = origWords.Count > 0 ? (double)i / origWords.Count : 0;
        
        // Находим ближайшее слово в переводе по позиции
        int bestMatchIndex = -1;
        double minDistance = double.MaxValue;
        
        for (int j = 0; j < transWords.Count; j++)
        {
            double transRelativePos = transWords.Count > 0 ? (double)j / transWords.Count : 0;
            double distance = Math.Abs(origRelativePos - transRelativePos);
            
            if (distance < minDistance)
            {
                minDistance = distance;
                bestMatchIndex = j;
            }
        }
        
        if (bestMatchIndex >= 0 && bestMatchIndex < transWords.Count)
        {
            var transWord = transWords[bestMatchIndex];
            
            // Добавляем пару, если еще не добавлена
            if (!pairs.ContainsKey(origWord.word))
            {
                pairs[origWord.word] = transWord.word;
            }
        }
    }
    
    return pairs;
}
```

### Что делает:

Сопоставляет слова в предложении на основе **относительной позиции**. Слово в позиции 0.5 (середина) в оригинале ищет слово в позиции ~0.5 в переводе.

### Пошаговое объяснение:

1. **Извлечение слов** - получаем слова с позициями из обоих предложений

2. **Для каждого английского слова:**
   - Вычисляем относительную позицию: `позиция / общее_количество_слов`
   - Ищем русское слово с ближайшей относительной позицией

3. **Создание пары** - сопоставляем слова с минимальным расстоянием позиций

### Примеры:

#### Пример 1: Простое предложение

```csharp
string original = "Hello beautiful world";
string translated = "Привет красивый мир";

var result = AlignWordsInSentence(original, translated);
// Результат:
// {
//   "hello" → "привет",
//   "beautiful" → "красивый",
//   "world" → "мир"
// }
```

**Детальный расчет:**

1. Извлечение слов:
   ```
   origWords = [
     ("hello", 0),      // позиция 0 из 3 = 0.0
     ("beautiful", 6),  // позиция 1 из 3 = 0.33
     ("world", 16)      // позиция 2 из 3 = 0.67
   ]
   
   transWords = [
     ("привет", 0),     // позиция 0 из 3 = 0.0
     ("красивый", 7),   // позиция 1 из 3 = 0.33
     ("мир", 17)         // позиция 2 из 3 = 0.67
   ]
   ```

2. Сопоставление "hello" (относительная позиция 0.0):
   ```
   Расстояния до русских слов:
   - "привет" (0.0): |0.0 - 0.0| = 0.0  ← минимальное!
   - "красивый" (0.33): |0.0 - 0.33| = 0.33
   - "мир" (0.67): |0.0 - 0.67| = 0.67
   
   Результат: "hello" → "привет"
   ```

3. Сопоставление "beautiful" (относительная позиция 0.33):
   ```
   Расстояния:
   - "привет" (0.0): |0.33 - 0.0| = 0.33
   - "красивый" (0.33): |0.33 - 0.33| = 0.0  ← минимальное!
   - "мир" (0.67): |0.33 - 0.67| = 0.34
   
   Результат: "beautiful" → "красивый"
   ```

4. Сопоставление "world" (относительная позиция 0.67):
   ```
   Расстояния:
   - "привет" (0.0): |0.67 - 0.0| = 0.67
   - "красивый" (0.33): |0.67 - 0.33| = 0.34
   - "мир" (0.67): |0.67 - 0.67| = 0.0  ← минимальное!
   
   Результат: "world" → "мир"
   ```

#### Пример 2: Разная длина предложений

```csharp
string original = "Hello world";        // 2 слова
string translated = "Привет красивый мир";  // 3 слова

var result = AlignWordsInSentence(original, translated);
```

**Расчет:**

1. Относительные позиции:
   ```
   original:  ["hello" (0.0), "world" (0.5)]
   translated: ["привет" (0.0), "красивый" (0.33), "мир" (0.67)]
   ```

2. Сопоставление "hello" (0.0):
   ```
   - "привет" (0.0): расстояние = 0.0  ← лучшее
   - "красивый" (0.33): расстояние = 0.33
   - "мир" (0.67): расстояние = 0.67
   
   Результат: "hello" → "привет"
   ```

3. Сопоставление "world" (0.5):
   ```
   - "привет" (0.0): расстояние = 0.5
   - "красивый" (0.33): расстояние = 0.17  ← лучшее
   - "мир" (0.67): расстояние = 0.17
   
   Проблема: два слова с одинаковым расстоянием!
   Алгоритм выберет первое найденное: "красивый"
   Результат: "world" → "красивый" (неправильно!)
   ```

**Проблема этого алгоритма:**
- Не учитывает длину слова
- Может неправильно сопоставить при разной длине предложений
- Не проверяет, использовано ли уже русское слово

---

## AlignWordsByFrequency

### Код:

```csharp
private Dictionary<string, List<string>> AlignWordsByFrequency(string originalText, string translatedText)
{
    var wordPairs = new Dictionary<string, List<string>>();
    
    var origWords = ExtractWordsWithPositions(originalText).Select(w => w.word).ToList();
    var transWords = ExtractWordsWithPositions(translatedText).Select(w => w.word).ToList();
    
    // Подсчитываем частоту слов
    var origFreq = origWords.GroupBy(w => w).ToDictionary(g => g.Key, g => g.Count());
    var transFreq = transWords.GroupBy(w => w).ToDictionary(g => g.Key, g => g.Count());
    
    // Сортируем слова по частоте
    var sortedOrig = origFreq.OrderByDescending(kvp => kvp.Value).ToList();
    var sortedTrans = transFreq.OrderByDescending(kvp => kvp.Value).ToList();
    
    // Сопоставляем слова с похожей частотой
    for (int i = 0; i < Math.Min(sortedOrig.Count, sortedTrans.Count); i++)
    {
        var origWord = sortedOrig[i].Key;
        var transWord = sortedTrans[i].Key;
        
        if (!wordPairs.ContainsKey(origWord))
        {
            wordPairs[origWord] = new List<string>();
        }
        
        if (!wordPairs[origWord].Contains(transWord))
        {
            wordPairs[origWord].Add(transWord);
        }
    }
    
    return wordPairs;
}
```

### Что делает:

Сопоставляет слова на основе **частоты встречаемости**. Идея: если слово часто встречается в оригинале, его перевод тоже должен часто встречаться.

### Пошаговое объяснение:

1. **Извлечение слов** - получаем все слова из обоих текстов

2. **Подсчет частоты** - считаем, сколько раз каждое слово встречается
   - `GroupBy(w => w)` - группируем одинаковые слова
   - `ToDictionary(g => g.Key, g => g.Count())` - создаем словарь: слово → количество

3. **Сортировка по частоте** - сортируем слова от самых частых к редким

4. **Сопоставление** - сопоставляем слова с одинаковым рангом частоты

### Примеры:

#### Пример 1: Простой текст

```csharp
string original = "hello hello world hello";
string translated = "привет привет мир привет";

var result = AlignWordsByFrequency(original, translated);
// Результат:
// {
//   "hello" → ["привет"],  // Оба встречаются 3 раза
//   "world" → ["мир"]       // Оба встречаются 1 раз
// }
```

**Детальный расчет:**

1. Подсчет частоты:
   ```
   origWords = ["hello", "hello", "world", "hello"]
   origFreq = {
     "hello" → 3,  // Встречается 3 раза
     "world" → 1   // Встречается 1 раз
   }
   
   transWords = ["привет", "привет", "мир", "привет"]
   transFreq = {
     "привет" → 3,  // Встречается 3 раза
     "мир" → 1      // Встречается 1 раз
   }
   ```

2. Сортировка:
   ```
   sortedOrig = [
     ("hello", 3),   // Самое частое
     ("world", 1)    // Редкое
   ]
   
   sortedTrans = [
     ("привет", 3),   // Самое частое
     ("мир", 1)       // Редкое
   ]
   ```

3. Сопоставление:
   ```
   i=0: "hello" (ранг 1) ↔ "привет" (ранг 1) → пара!
   i=1: "world" (ранг 2) ↔ "мир" (ранг 2) → пара!
   ```

#### Пример 2: Разные частоты

```csharp
string original = "hello hello world";
string translated = "привет мир привет";

var result = AlignWordsByFrequency(original, translated);
// Результат:
// {
//   "hello" → ["привет"],  // Оба встречаются 2 раза
//   "world" → ["мир"]       // Оба встречаются 1 раз
// }
```

**Расчет:**

1. Частоты:
   ```
   origFreq = {
     "hello" → 2,
     "world" → 1
   }
   
   transFreq = {
     "привет" → 2,
     "мир" → 1
   }
   ```

2. Сортировка:
   ```
   sortedOrig = [("hello", 2), ("world", 1)]
   sortedTrans = [("привет", 2), ("мир", 1)]
   ```

3. Сопоставление:
   ```
   "hello" (2) ↔ "привет" (2) ✓
   "world" (1) ↔ "мир" (1) ✓
   ```

#### Пример 3: Несовпадение частот

```csharp
string original = "hello hello hello world";
string translated = "привет мир привет";

var result = AlignWordsByFrequency(original, translated);
// Результат:
// {
//   "hello" → ["привет"],  // Неправильно! "hello" встречается 3 раза, "привет" - 2
//   "world" → ["мир"]       // Правильно
// }
```

**Проблема:**
- Алгоритм сопоставляет по рангу, а не по точной частоте
- "hello" (3 раза, ранг 1) сопоставляется с "привет" (2 раза, ранг 1)
- Это может дать неправильные результаты

### Ограничения:

1. **Не учитывает позицию** - только частоту
2. **Может давать ошибки** - если частоты не совпадают точно
3. **Не проверяет контекст** - не смотрит на окружающие слова

---

## AlignWordsAdvanced

### Код:

```csharp
public Dictionary<string, string> AlignWordsAdvanced(string originalText, string translatedText)
{
    var wordPairs = new Dictionary<string, string>();
    
    // Разбиваем на предложения
    var originalSentences = SplitIntoSentences(originalText);
    var translatedSentences = SplitIntoSentences(translatedText);
    
    // Если количество предложений совпадает, работаем по предложениям
    if (originalSentences.Count == translatedSentences.Count && originalSentences.Count > 0)
    {
        for (int s = 0; s < originalSentences.Count; s++)
        {
            var origSent = originalSentences[s];
            var transSent = translatedSentences[s];
            
            var sentencePairs = AlignWordsInSentenceImproved(origSent, transSent);
            
            // Объединяем пары, выбирая наиболее частые переводы
            foreach (var pair in sentencePairs)
            {
                if (!wordPairs.ContainsKey(pair.Key))
                {
                    wordPairs[pair.Key] = pair.Value;
                }
                else
                {
                    // Если уже есть перевод, оставляем более частый
                    // Пока просто оставляем первый
                }
            }
        }
    }
    else
    {
        // Если предложения не совпадают, используем улучшенный метод по всему тексту
        wordPairs = AlignWordsByContext(originalText, translatedText);
    }
    
    return wordPairs;
}
```

### Что делает:

**Главный метод** для сопоставления слов. Использует улучшенные алгоритмы и работает по предложениям, если возможно.

### Стратегия работы:

1. **Проверка структуры** - разбивает тексты на предложения
2. **Если предложения совпадают** - использует точный метод `AlignWordsInSentenceImproved`
3. **Если не совпадают** - использует метод по контексту `AlignWordsByContext`

### Примеры:

#### Пример 1: Идеальное совпадение

```csharp
string original = "Hello beautiful world. How are you?";
string translated = "Привет красивый мир. Как дела?";

var result = AlignWordsAdvanced(original, translated);
// Результат:
// {
//   "hello" → "привет",
//   "beautiful" → "красивый",
//   "world" → "мир",
//   "how" → "как",
//   "are" → "дела"
// }
```

**Процесс:**

1. Разбиение:
   ```
   originalSentences = ["Hello beautiful world", "How are you"]
   translatedSentences = ["Привет красивый мир", "Как дела"]
   Count совпадает (2 = 2) ✓
   ```

2. Сопоставление первого предложения:
   ```
   "Hello beautiful world" ↔ "Привет красивый мир"
   → AlignWordsInSentenceImproved
   → {"hello": "привет", "beautiful": "красивый", "world": "мир"}
   ```

3. Сопоставление второго предложения:
   ```
   "How are you" ↔ "Как дела"
   → AlignWordsInSentenceImproved
   → {"how": "как", "are": "дела"}
   ```

4. Объединение:
   ```
   wordPairs = {
     "hello": "привет",
     "beautiful": "красивый",
     "world": "мир",
     "how": "как",
     "are": "дела"
   }
   ```

#### Пример 2: Несовпадение предложений

```csharp
string original = "Hello world. How are you?";
string translated = "Привет мир как дела";  // Одно предложение

var result = AlignWordsAdvanced(original, translated);
// Вызывается AlignWordsByContext
```

---

## AlignWordsInSentenceImproved

### Код:

```csharp
private Dictionary<string, string> AlignWordsInSentenceImproved(string original, string translated)
{
    var pairs = new Dictionary<string, string>();
    
    // Извлекаем слова с позициями
    var origWords = ExtractWordsWithPositions(original);
    var transWords = ExtractWordsWithPositions(translated);
    
    // Фильтруем слишком короткие слова (меньше 3 символов) - они менее надежны
    var origWordsFiltered = origWords.Where(w => w.word.Length >= 3).ToList();
    var transWordsFiltered = transWords.Where(w => w.word.Length >= 3).ToList();
    
    if (origWordsFiltered.Count == 0 || transWordsFiltered.Count == 0)
    {
        return pairs;
    }
    
    // Создаем матрицу оценок
    var scores = new Dictionary<(string orig, string trans), double>();
    
    for (int i = 0; i < origWordsFiltered.Count; i++)
    {
        for (int j = 0; j < transWordsFiltered.Count; j++)
        {
            var origWord = origWordsFiltered[i].word;
            var transWord = transWordsFiltered[j].word;
            
            // Оценка на основе относительной позиции в предложении
            double origPos = (double)i / origWordsFiltered.Count;
            double transPos = (double)j / transWordsFiltered.Count;
            double positionScore = 1.0 - Math.Abs(origPos - transPos);
            
            // Оценка на основе длины (длинные слова более уникальны)
            double lengthBonus = Math.Min(origWord.Length, transWord.Length) / 10.0;
            lengthBonus = Math.Min(lengthBonus, 0.5); // Максимум 0.5
            
            // Общая оценка
            double score = positionScore * 0.8 + lengthBonus * 0.2;
            
            scores[(origWord, transWord)] = score;
        }
    }
    
    // Выбираем лучшие пары (жадный алгоритм)
    var usedTrans = new HashSet<string>();
    var sortedScores = scores.OrderByDescending(kvp => kvp.Value).ToList();
    
    foreach (var scoreEntry in sortedScores)
    {
        var origWord = scoreEntry.Key.orig;
        var transWord = scoreEntry.Key.trans;
        
        if (!pairs.ContainsKey(origWord) && !usedTrans.Contains(transWord) && scoreEntry.Value > 0.4)
        {
            pairs[origWord] = transWord;
            usedTrans.Add(transWord);
        }
    }
    
    return pairs;
}
```

### Что делает:

**Самый точный алгоритм** сопоставления. Использует:
1. **Фильтрацию коротких слов** - игнорирует слова короче 3 символов
2. **Матрицу оценок** - вычисляет оценку для каждой возможной пары
3. **Жадный алгоритм** - выбирает лучшие пары последовательно

### Пошаговое объяснение:

#### Шаг 1: Фильтрация

```csharp
var origWordsFiltered = origWords.Where(w => w.word.Length >= 3).ToList();
```

**Зачем:**
- Короткие слова ("is", "am", "to") часто переводятся по-разному
- Менее надежны для сопоставления
- Фильтруем для повышения точности

**Пример:**
```
origWords = [("hello", 0), ("is", 6), ("beautiful", 9)]
origWordsFiltered = [("hello", 0), ("beautiful", 9)]  // "is" удалено
```

#### Шаг 2: Создание матрицы оценок

Для каждой пары (англ_слово, рус_слово) вычисляем оценку:

```csharp
double origPos = (double)i / origWordsFiltered.Count;
double transPos = (double)j / transWordsFiltered.Count;
double positionScore = 1.0 - Math.Abs(origPos - transPos);
```

**Оценка позиции:**
- Если позиции совпадают (0.0 и 0.0) → `positionScore = 1.0` (идеально)
- Если позиции далеки (0.0 и 1.0) → `positionScore = 0.0` (плохо)

```csharp
double lengthBonus = Math.Min(origWord.Length, transWord.Length) / 10.0;
lengthBonus = Math.Min(lengthBonus, 0.5);
```

**Оценка длины:**
- Длинные слова более уникальны
- "beautiful" (9 букв) более уникально, чем "is" (2 буквы)
- Бонус до 0.5

```csharp
double score = positionScore * 0.8 + lengthBonus * 0.2;
```

**Общая оценка:**
- 80% веса - позиция (главный фактор)
- 20% веса - длина (вспомогательный фактор)

#### Шаг 3: Жадный алгоритм выбора

```csharp
var sortedScores = scores.OrderByDescending(kvp => kvp.Value).ToList();

foreach (var scoreEntry in sortedScores)
{
    if (!pairs.ContainsKey(origWord) && !usedTrans.Contains(transWord) && score > 0.4)
    {
        pairs[origWord] = transWord;
        usedTrans.Add(transWord);
    }
}
```

**Логика:**
1. Сортируем все пары по оценке (от лучшей к худшей)
2. Проходим по отсортированному списку
3. Если английское слово еще не сопоставлено И русское слово еще не использовано И оценка > 0.4:
   - Создаем пару
   - Помечаем русское слово как использованное

**Порог 0.4:**
- Отсекает плохие сопоставления
- Если оценка < 0.4, сопоставление считается ненадежным

### Примеры:

#### Пример 1: Идеальное сопоставление

```csharp
string original = "Hello beautiful world";
string translated = "Привет красивый мир";

var result = AlignWordsInSentenceImproved(original, translated);
// Результат:
// {
//   "hello" → "привет",
//   "beautiful" → "красивый",
//   "world" → "мир"
// }
```

**Детальный расчет:**

1. Извлечение и фильтрация:
   ```
   origWords = [("hello", 0), ("beautiful", 6), ("world", 16)]
   origWordsFiltered = [("hello", 0), ("beautiful", 6), ("world", 16)]  // Все >= 3
   
   transWords = [("привет", 0), ("красивый", 7), ("мир", 17)]
   transWordsFiltered = [("привет", 0), ("красивый", 7), ("мир", 17)]
   ```

2. Матрица оценок (упрощенная):

   | Англ\Рус | привет (0.0) | красивый (0.33) | мир (0.67) |
   |----------|--------------|-----------------|-----------|
   | hello (0.0) | **0.9** | 0.636 | 0.324 |
   | beautiful (0.33) | 0.636 | **0.85** | 0.636 |
   | world (0.67) | 0.324 | 0.636 | **0.8** |

   **Расчет для ("hello", "привет"):**
   ```
   origPos = 0 / 3 = 0.0
   transPos = 0 / 3 = 0.0
   positionScore = 1.0 - |0.0 - 0.0| = 1.0
   
   lengthBonus = min(5, 6) / 10.0 = 0.5 (ограничено до 0.5)
   
   score = 1.0 × 0.8 + 0.5 × 0.2 = 0.8 + 0.1 = 0.9
   ```

   **Расчет для ("hello", "красивый"):**
   ```
   origPos = 0.0
   transPos = 0.33
   positionScore = 1.0 - |0.0 - 0.33| = 0.67
   
   lengthBonus = min(5, 8) / 10.0 = 0.5
   
   score = 0.67 × 0.8 + 0.5 × 0.2 = 0.536 + 0.1 = 0.636
   ```

3. Сортировка оценок:
   ```
   sortedScores = [
     (("hello", "привет"), 0.9),
     (("beautiful", "красивый"), 0.85),
     (("world", "мир"), 0.8),
     (("beautiful", "привет"), 0.636),
     (("beautiful", "мир"), 0.636),
     (("hello", "красивый"), 0.636),
     (("world", "красивый"), 0.636),
     (("hello", "мир"), 0.324),
     (("world", "привет"), 0.324)
   ]
   ```

4. Жадный выбор:
   ```
   Итерация 1: (("hello", "привет"), 0.9)
   - "hello" не в pairs ✓
   - "привет" не в usedTrans ✓
   - score (0.9) > 0.4 ✓
   → pairs["hello"] = "привет"
   → usedTrans = {"привет"}
   
   Итерация 2: (("beautiful", "красивый"), 0.85)
   - "beautiful" не в pairs ✓
   - "красивый" не в usedTrans ✓
   - score (0.85) > 0.4 ✓
   → pairs["beautiful"] = "красивый"
   → usedTrans = {"привет", "красивый"}
   
   Итерация 3: (("world", "мир"), 0.8)
   - "world" не в pairs ✓
   - "мир" не в usedTrans ✓
   - score (0.8) > 0.4 ✓
   → pairs["world"] = "мир"
   → usedTrans = {"привет", "красивый", "мир"}
   
   Итерация 4: (("beautiful", "привет"), 0.636)
   - "beautiful" уже в pairs ✗ (пропускаем)
   
   Итерация 5: (("beautiful", "мир"), 0.636)
   - "beautiful" уже в pairs ✗ (пропускаем)
   
   ... остальные пропускаются
   ```

5. Результат:
   ```
   pairs = {
     "hello": "привет",
     "beautiful": "красивый",
     "world": "мир"
   }
   ```

#### Пример 2: Фильтрация коротких слов

```csharp
string original = "I am happy";
string translated = "Я счастлив";

var result = AlignWordsInSentenceImproved(original, translated);
// Результат:
// {
//   "happy" → "счастлив"
// }
```

**Объяснение:**
```
origWords = [("i", 0), ("am", 2), ("happy", 5)]
origWordsFiltered = [("happy", 5)]  // "i" и "am" удалены (< 3 символов)

transWords = [("я", 0), ("счастлив", 2)]
transWordsFiltered = [("счастлив", 2)]  // "я" удалено (< 3 символов)

Матрица оценок:
- ("happy", "счастлив"): score = 1.0 (единственная пара)

Результат: {"happy": "счастлив"}
```

#### Пример 3: Низкая оценка (порог 0.4)

```csharp
string original = "Hello world";
string translated = "Мир привет";  // Слова в обратном порядке

var result = AlignWordsInSentenceImproved(original, translated);
```

**Расчет:**

1. Позиции:
   ```
   original: ["hello" (0.0), "world" (0.5)]
   translated: ["мир" (0.0), "привет" (0.5)]
   ```

2. Матрица оценок:
   ```
   ("hello", "мир"): 
   - positionScore = 1.0 - |0.0 - 0.0| = 1.0
   - lengthBonus = min(5, 3) / 10.0 = 0.3
   - score = 1.0 × 0.8 + 0.3 × 0.2 = 0.86 ✓
   
   ("hello", "привет"):
   - positionScore = 1.0 - |0.0 - 0.5| = 0.5
   - lengthBonus = min(5, 6) / 10.0 = 0.5
   - score = 0.5 × 0.8 + 0.5 × 0.2 = 0.5 ✓
   
   ("world", "мир"):
   - positionScore = 1.0 - |0.5 - 0.0| = 0.5
   - lengthBonus = min(5, 3) / 10.0 = 0.3
   - score = 0.5 × 0.8 + 0.3 × 0.2 = 0.46 ✓
   
   ("world", "привет"):
   - positionScore = 1.0 - |0.5 - 0.5| = 1.0
   - lengthBonus = min(5, 6) / 10.0 = 0.5
   - score = 1.0 × 0.8 + 0.5 × 0.2 = 0.9 ✓
   ```

3. Сортировка:
   ```
   [("world", "привет", 0.9),
    ("hello", "мир", 0.86),
    ("hello", "привет", 0.5),
    ("world", "мир", 0.46)]
   ```

4. Выбор:
   ```
   Итерация 1: ("world", "привет", 0.9) → пара!
   Итерация 2: ("hello", "мир", 0.86) → пара!
   ```

5. Результат:
   ```
   {"world": "привет", "hello": "мир"}  // Неправильно из-за обратного порядка!
   ```

**Проблема:** Алгоритм может ошибиться, если слова в переводе расположены в другом порядке.

---

## AlignWordsByContext

### Код:

```csharp
private Dictionary<string, string> AlignWordsByContext(string originalText, string translatedText)
{
    var wordPairs = new Dictionary<string, string>();
    
    // Разбиваем на слова
    var origWords = Regex.Matches(originalText, @"\b\w+\b")
        .Cast<Match>()
        .Select(m => m.Value.ToLower())
        .Where(w => w.Length >= 3) // Только слова длиннее 3 символов
        .ToList();
    
    var transWords = Regex.Matches(translatedText, @"\b\w+\b")
        .Cast<Match>()
        .Select(m => m.Value.ToLower())
        .Where(w => w.Length >= 3)
        .ToList();
    
    if (origWords.Count == 0 || transWords.Count == 0)
    {
        return wordPairs;
    }
    
    // Подсчитываем частоту слов
    var origFreq = origWords.GroupBy(w => w).ToDictionary(g => g.Key, g => g.Count());
    var transFreq = transWords.GroupBy(w => w).ToDictionary(g => g.Key, g => g.Count());
    
    // Сортируем по частоте
    var sortedOrig = origFreq.OrderByDescending(kvp => kvp.Value).ToList();
    var sortedTrans = transFreq.OrderByDescending(kvp => kvp.Value).ToList();
    
    // Сопоставляем слова с похожей частотой и позицией
    var usedTrans = new HashSet<string>();
    
    foreach (var origEntry in sortedOrig)
    {
        var origWord = origEntry.Key;
        var origCount = origEntry.Value;
        
        // Ищем слово с похожей частотой
        var bestMatch = sortedTrans
            .Where(t => !usedTrans.Contains(t.Key) && Math.Abs(t.Value - origCount) <= 2)
            .FirstOrDefault();
        
        if (bestMatch.Key != null)
        {
            wordPairs[origWord] = bestMatch.Key;
            usedTrans.Add(bestMatch.Key);
        }
    }
    
    return wordPairs;
}
```

### Что делает:

Альтернативный метод сопоставления, используемый когда предложения не совпадают. Сопоставляет слова по частоте с учетом допустимой разницы.

### Ключевые отличия от AlignWordsByFrequency:

1. **Фильтрация коротких слов** - только слова >= 3 символов
2. **Допустимая разница частот** - `Math.Abs(t.Value - origCount) <= 2`
3. **Проверка использования** - русское слово используется только один раз

### Примеры:

#### Пример 1: Точное совпадение частот

```csharp
string original = "hello hello world";
string translated = "привет привет мир";

var result = AlignWordsByContext(original, translated);
// Результат:
// {
//   "hello" → "привет",  // Оба встречаются 2 раза
//   "world" → "мир"       // Оба встречаются 1 раз
// }
```

**Расчет:**

1. Частоты:
   ```
   origFreq = {"hello": 2, "world": 1}
   transFreq = {"привет": 2, "мир": 1}
   ```

2. Сортировка:
   ```
   sortedOrig = [("hello", 2), ("world", 1)]
   sortedTrans = [("привет", 2), ("мир", 1)]
   ```

3. Сопоставление:
   ```
   "hello" (2):
   - Ищем в sortedTrans: частоты 2 или близкие (0-4)
   - "привет" (2): |2 - 2| = 0 <= 2 ✓
   - Результат: "hello" → "привет"
   - usedTrans = {"привет"}
   
   "world" (1):
   - Ищем в sortedTrans: частоты 1 или близкие (-1-3)
   - "привет" (2): |1 - 2| = 1 <= 2, но уже использовано ✗
   - "мир" (1): |1 - 1| = 0 <= 2 ✓
   - Результат: "world" → "мир"
   ```

#### Пример 2: Допустимая разница частот

```csharp
string original = "hello hello hello world";
string translated = "привет привет мир";

var result = AlignWordsByContext(original, translated);
// Результат:
// {
//   "hello" → "привет",  // 3 vs 2, разница = 1 <= 2 ✓
//   "world" → "мир"       // 1 vs 1, разница = 0 <= 2 ✓
// }
```

**Расчет:**

1. Частоты:
   ```
   origFreq = {"hello": 3, "world": 1}
   transFreq = {"привет": 2, "мир": 1}
   ```

2. Сопоставление:
   ```
   "hello" (3):
   - "привет" (2): |3 - 2| = 1 <= 2 ✓
   - Результат: "hello" → "привет"
   
   "world" (1):
   - "привет" (2): |1 - 2| = 1 <= 2, но уже использовано ✗
   - "мир" (1): |1 - 1| = 0 <= 2 ✓
   - Результат: "world" → "мир"
   ```

#### Пример 3: Большая разница частот

```csharp
string original = "hello hello hello hello hello world";
string translated = "привет мир";

var result = AlignWordsByContext(original, translated);
// Результат:
// {
//   "hello" → "привет",  // 5 vs 1, разница = 4 > 2 ✗, но это единственный вариант
//   "world" → "мир"       // 1 vs 1, разница = 0 <= 2 ✓
// }
```

**Проблема:**
- Разница частот 4 > 2, но других вариантов нет
- Алгоритм все равно сопоставит (берет первый доступный)

---

## Примеры работы алгоритмов

### Полный пример: Обучение системы

**Входные данные:**
```
Оригинал: "Hello beautiful world. How are you?"
Перевод:  "Привет красивый мир. Как дела?"
```

**Процесс:**

1. **Вызов `AlignWordsAdvanced`:**
   ```
   originalSentences = ["Hello beautiful world", "How are you"]
   translatedSentences = ["Привет красивый мир", "Как дела"]
   Count совпадает (2 = 2) ✓
   ```

2. **Сопоставление первого предложения:**
   ```
   "Hello beautiful world" ↔ "Привет красивый мир"
   → AlignWordsInSentenceImproved
   
   Матрица оценок:
   - ("hello", "привет"): 0.9
   - ("beautiful", "красивый"): 0.85
   - ("world", "мир"): 0.8
   
   Результат: {
     "hello": "привет",
     "beautiful": "красивый",
     "world": "мир"
   }
   ```

3. **Сопоставление второго предложения:**
   ```
   "How are you" ↔ "Как дела"
   → AlignWordsInSentenceImproved
   
   Фильтрация:
   - "how" (3) ✓
   - "are" (3) ✓
   - "you" (3) ✓
   - "как" (3) ✓
   - "дела" (4) ✓
   
   Матрица оценок:
   - ("how", "как"): 0.8
   - ("are", "дела"): 0.7
   - ("you", "дела"): 0.5 (но "дела" уже использовано)
   
   Результат: {
     "how": "как",
     "are": "дела"
   }
   ```

4. **Объединение результатов:**
   ```
   wordPairs = {
     "hello": "привет",
     "beautiful": "красивый",
     "world": "мир",
     "how": "как",
     "are": "дела"
   }
   ```

5. **Сохранение в БД:**
   ```
   - "hello" → "привет" (Frequency = 1, Confidence = 0.8)
   - "beautiful" → "красивый" (Frequency = 1, Confidence = 0.8)
   - "world" → "мир" (Frequency = 1, Confidence = 0.8)
   - "how" → "как" (Frequency = 1, Confidence = 0.8)
   - "are" → "дела" (Frequency = 1, Confidence = 0.8)
   ```

### Пример с ошибкой: Разный порядок слов

**Входные данные:**
```
Оригинал: "Hello world"
Перевод:  "Мир привет"  // Слова в обратном порядке
```

**Процесс:**

1. **Сопоставление:**
   ```
   "Hello world" ↔ "Мир привет"
   → AlignWordsInSentenceImproved
   
   Позиции:
   - "hello" (0.0), "world" (0.5)
   - "мир" (0.0), "привет" (0.5)
   
   Матрица оценок:
   - ("hello", "мир"): 0.86  ← неправильно!
   - ("world", "привет"): 0.9  ← неправильно!
   
   Результат: {
     "hello": "мир",      // ОШИБКА!
     "world": "привет"    // ОШИБКА!
   }
   ```

**Проблема:** Алгоритм не учитывает семантику, только позицию.

---

## Итоговая таблица сравнения алгоритмов

| Алгоритм | Точность | Скорость | Когда использовать |
|----------|----------|----------|-------------------|
| `AlignWords` | Средняя | Быстрая | Базовый вариант |
| `AlignWordsInSentence` | Низкая | Очень быстрая | Простые случаи |
| `AlignWordsByFrequency` | Низкая | Быстрая | Когда предложения не совпадают |
| `AlignWordsAdvanced` | Высокая | Средняя | **Рекомендуется** |
| `AlignWordsInSentenceImproved` | Очень высокая | Средняя | Внутри `AlignWordsAdvanced` |
| `AlignWordsByContext` | Средняя | Средняя | Когда предложения не совпадают |

---

## Заключение

**WordAlignmentService** решает сложную задачу сопоставления слов между языками. Основные принципы:

1. **Позиция важна** - слова в похожих позициях часто соответствуют друг другу
2. **Длина имеет значение** - длинные слова более уникальны
3. **Частота помогает** - частые слова легче сопоставить
4. **Фильтрация улучшает точность** - короткие слова менее надежны
5. **Жадный алгоритм работает** - последовательный выбор лучших пар дает хорошие результаты

**Ограничения:**
- Не учитывает семантику (значение слов)
- Может ошибиться при разном порядке слов
- Требует совпадения структуры текстов для лучшей точности

**Улучшения (для будущего):**
- Учет контекста (окружающие слова)
- Использование N-грамм (фраз)
- Машинное обучение для улучшения оценок
- Учет морфологии (формы слов)

