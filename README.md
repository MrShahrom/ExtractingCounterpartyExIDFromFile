
---

## README.md для проекта `ExtractingCounterpartyExIDFromFile`

```markdown
# ExtractingCounterpartyExIDFromFile

Консольное приложение на C# для извлечения значений из тега `CounterpartyExternalId` из XML-файлов.

## О проекте

Этот проект предназначен для обработки XML-файлов, в которых содержатся документы с тегом:

```xml
<CounterpartyExternalId>...</CounterpartyExternalId>
```
Программа:

читает все XML-файлы из папки InputFile
ищет во всех документах тег CounterpartyExternalId
извлекает значения из этого тега
удаляет дубликаты
объединяет найденные значения в одну строку через запятую
сохраняет результат в отдельный текстовый файл в папку OutputFile
Проект полезен, когда нужно быстро собрать список идентификаторов контрагентов из большого XML-файла или из набора XML-файлов.

Основная задача

На входе есть XML-файл примерно такого вида:
```
<?xml version="1.0" encoding="utf-8"?>
<Data>
  <Document>
    <ID></ID>
    <ExternalID>75422709932</ExternalID>
    <CounterpartyExternalId>3349926331</CounterpartyExternalId>
  </Document>
  <Document>
    <ID></ID>
    <ExternalID>75423449488</ExternalID>
    <CounterpartyExternalId>3349926331</CounterpartyExternalId>
  </Document>
  <Document>
    <ID></ID>
    <ExternalID>81949367154</ExternalID>
    <CounterpartyExternalId>79620405788</CounterpartyExternalId>
  </Document>
</Data>
```
На выходе получается файл такого вида:
```
3349926331, 79620405788
```
Как использовать
Вариант 1. Через Rider или Visual Studio

Открой проект

Помести один или несколько XML-файлов в папку InputFile

Запусти программу

После завершения открой папку OutputFile

Там появится файл counterparty_external_ids.txt
