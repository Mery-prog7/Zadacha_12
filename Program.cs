using System;
using System.Collections.Generic;

// Базовый класс MyVector (аналог List<T> или Vector<T>)
public class MyVector<T>
{
    protected T[] items;
    protected int size;

    // Конструкторы
    public MyVector()
    {
        items = new T[10];
        size = 0;
    }

    public MyVector(int initialCapacity)
    {
        if (initialCapacity < 0)
            throw new ArgumentOutOfRangeException(nameof(initialCapacity), "Емкость не может быть отрицательной");

        items = new T[initialCapacity];
        size = 0;
    }

    public MyVector(MyVector<T> other)
    {
        if (other == null)
            throw new ArgumentNullException(nameof(other));

        items = new T[other.items.Length];
        size = other.size;
        Array.Copy(other.items, items, size);
    }

    // Метод для добавления элемента в конец
    public void Add(T item)
    {
        EnsureCapacity(size + 1);
        items[size++] = item;
    }

    // Метод для удаления элемента по индексу
    public T RemoveAt(int index)
    {
        if (index < 0 || index >= size)
            throw new ArgumentOutOfRangeException(nameof(index));

        T removedItem = items[index];

        // Сдвигаем элементы
        for (int i = index; i < size - 1; i++)
        {
            items[i] = items[i + 1];
        }

        items[--size] = default(T);
        return removedItem;
    }

    // Метод для получения элемента по индексу
    public T Get(int index)
    {
        if (index < 0 || index >= size)
            throw new ArgumentOutOfRangeException(nameof(index));

        return items[index];
    }

    // Метод для установки элемента по индексу
    public void Set(int index, T item)
    {
        if (index < 0 || index >= size)
            throw new ArgumentOutOfRangeException(nameof(index));

        items[index] = item;
    }

    // Метод для получения размера вектора
    public int Size()
    {
        return size;
    }

    // Метод для проверки пустоты
    public bool IsEmpty()
    {
        return size == 0;
    }

    // Метод для очистки вектора
    public void Clear()
    {
        for (int i = 0; i < size; i++)
        {
            items[i] = default(T);
        }
        size = 0;
    }

    // Метод для поиска элемента
    public int IndexOf(T item)
    {
        for (int i = 0; i < size; i++)
        {
            if (EqualityComparer<T>.Default.Equals(items[i], item))
                return i;
        }
        return -1;
    }

    // Метод для проверки наличия элемента
    public bool Contains(T item)
    {
        return IndexOf(item) != -1;
    }

    // Вспомогательный метод для обеспечения емкости
    protected void EnsureCapacity(int minCapacity)
    {
        if (minCapacity > items.Length)
        {
            int newCapacity = items.Length == 0 ? 4 : items.Length * 2;
            if (newCapacity < minCapacity)
                newCapacity = minCapacity;

            T[] newItems = new T[newCapacity];
            Array.Copy(items, 0, newItems, 0, size);
            items = newItems;
        }
    }

    // Метод для получения элемента с конца без удаления
    public T LastElement()
    {
        if (size == 0)
            throw new InvalidOperationException("Вектор пуст");

        return items[size - 1];
    }

    // Метод для удаления последнего элемента
    public T RemoveLast()
    {
        if (size == 0)
            throw new InvalidOperationException("Вектор пуст");

        T item = items[--size];
        items[size] = default(T);
        return item;
    }

    // Метод для вставки элемента по индексу
    public void Insert(int index, T item)
    {
        if (index < 0 || index > size)
            throw new ArgumentOutOfRangeException(nameof(index));

        EnsureCapacity(size + 1);

        // Сдвигаем элементы вправо
        for (int i = size; i > index; i--)
        {
            items[i] = items[i - 1];
        }

        items[index] = item;
        size++;
    }
}

// Класс MyStack, унаследованный от MyVector
public class MyStack<T> : MyVector<T>
{
    // Конструкторы
    public MyStack() : base()
    {
    }

    public MyStack(int initialCapacity) : base(initialCapacity)
    {
    }

    public MyStack(MyStack<T> other) : base(other)
    {
    }

    // 1) Метод push(T item) для помещения элемента на вершину стека
    public void Push(T item)
    {
        // Используем метод Add родительского класса
        Add(item);
    }

    // 2) Метод pop() для извлечения верхнего элемента из стека
    public T Pop()
    {
        if (IsEmpty())
            throw new InvalidOperationException("Стек пуст. Невозможно извлечь элемент.");

        // Используем метод RemoveLast родительского класса
        return RemoveLast();
    }

    // 3) Метод peek() для возвращения верхнего элемента стека без его извлечения
    public T Peek()
    {
        if (IsEmpty())
            throw new InvalidOperationException("Стек пуст. Невозможно получить элемент.");

        // Используем метод LastElement родительского класса
        return LastElement();
    }

    // 4) Метод empty() для проверки, является ли стек пустым
    public bool Empty()
    {
        // Используем метод IsEmpty родительского класса
        return IsEmpty();
    }

    // 5) Метод search(T item) для поиска «глубины» объекта в стеке
    public int Search(T item)
    {
        // Ищем с вершины стека (последнего элемента)
        for (int i = size - 1; i >= 0; i--)
        {
            if (EqualityComparer<T>.Default.Equals(items[i], item))
            {
                // Верхний элемент имеет позицию 1
                return size - i;
            }
        }

        return -1; // Объект не найден
    }

    // Дополнительный метод для удобства - получение всех элементов стека
    public T[] ToArray()
    {
        T[] result = new T[size];
        Array.Copy(items, 0, result, 0, size);
        return result;
    }

    // Дополнительный метод для отображения содержимого стека
    public string GetStackContent()
    {
        if (size == 0)
            return "[Стек пуст]";

        string result = "Стек (сверху вниз): ";
        for (int i = size - 1; i >= 0; i--)
        {
            result += items[i];
            if (i > 0) result += ", ";
        }
        return result;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("ТЕСТИРОВАНИЕ КЛАССА MyStack");
        Console.WriteLine("===========================");
        Console.WriteLine();

        // 1. Создание стека и добавление элементов
        Console.WriteLine("1. Создание стека и добавление элементов (push):");
        MyStack<int> stack = new MyStack<int>();

        Console.WriteLine("Добавляем элементы: 10, 20, 30, 40, 50");
        stack.Push(10);
        stack.Push(20);
        stack.Push(30);
        stack.Push(40);
        stack.Push(50);

        Console.WriteLine(stack.GetStackContent());
        Console.WriteLine("Размер стека: " + stack.Size());
        Console.WriteLine();

        // 2. Просмотр верхнего элемента (peek)
        Console.WriteLine("2. Просмотр верхнего элемента (peek):");
        Console.WriteLine("Верхний элемент: " + stack.Peek());
        Console.WriteLine("Размер стека после peek: " + stack.Size());
        Console.WriteLine();

        // 3. Извлечение элементов (pop)
        Console.WriteLine("3. Извлечение элементов (pop):");
        Console.WriteLine("Извлекаем элемент: " + stack.Pop());
        Console.WriteLine(stack.GetStackContent());
        Console.WriteLine("Извлекаем элемент: " + stack.Pop());
        Console.WriteLine(stack.GetStackContent());
        Console.WriteLine("Размер стека: " + stack.Size());
        Console.WriteLine();

        // 4. Поиск элементов (search)
        Console.WriteLine("4. Поиск элементов (search):");
        Console.WriteLine("Поиск элемента 30: глубина = " + stack.Search(30));
        Console.WriteLine("Поиск элемента 10: глубина = " + stack.Search(10));
        Console.WriteLine("Поиск элемента 99 (отсутствует): глубина = " + stack.Search(99));
        Console.WriteLine();

        // 5. Проверка пустоты (empty)
        Console.WriteLine("5. Проверка пустоты (empty):");
        Console.WriteLine("Стек пуст? " + stack.Empty());
        Console.WriteLine();

        // 6. Очистка стека и обработка исключений
        Console.WriteLine("6. Очистка стека и обработка исключений:");

        while (!stack.Empty())
        {
            Console.WriteLine("Извлекаем: " + stack.Pop());
        }

        Console.WriteLine("Стек пуст? " + stack.Empty());

        // Попытка извлечь из пустого стека
        try
        {
            stack.Pop();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine("Исключение при pop из пустого стека: " + ex.Message);
        }

        // Попытка посмотреть верхний элемент пустого стека
        try
        {
            stack.Peek();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine("Исключение при peek в пустой стек: " + ex.Message);
        }
        Console.WriteLine();

        // 7. Работа со стеком строк
        Console.WriteLine("7. Работа со стеком строк:");
        MyStack<string> stringStack = new MyStack<string>();

        Console.WriteLine("Добавляем строки: \"Привет\", \"Мир\", \"C#\", \"Стек\"");
        stringStack.Push("Привет");
        stringStack.Push("Мир");
        stringStack.Push("C#");
        stringStack.Push("Стек");

        Console.WriteLine(stringStack.GetStackContent());
        Console.WriteLine("Поиск \"C#\": глубина = " + stringStack.Search("C#"));
        Console.WriteLine("Поиск \"Java\": глубина = " + stringStack.Search("Java"));
        Console.WriteLine();

        // 8. Тестирование конструктора копирования
        Console.WriteLine("8. Тестирование конструктора копирования:");
        MyStack<int> originalStack = new MyStack<int>();
        originalStack.Push(100);
        originalStack.Push(200);
        originalStack.Push(300);

        MyStack<int> copiedStack = new MyStack<int>(originalStack);
        Console.WriteLine("Оригинальный стек: " + originalStack.GetStackContent());
        Console.WriteLine("Скопированный стек: " + copiedStack.GetStackContent());

        // Изменяем оригинальный стек
        originalStack.Pop();
        Console.WriteLine("После изменения оригинала:");
        Console.WriteLine("Оригинальный стек: " + originalStack.GetStackContent());
        Console.WriteLine("Скопированный стек: " + copiedStack.GetStackContent());

        Console.ReadKey();
    }
}