// Хранилище данных
let books = [
    { id: 1, title: 'Война и мир', author: 'Толстой' },
    { id: 2, title: 'Мастер и Маргарита', author: 'Булгаков' }
];

// Функция навигации между экранами
function showScreen(screenId) {
    // Скрываем все экраны
    document.querySelectorAll('.screen').forEach(el => el.classList.remove('active'));
    // Показываем нужный
    document.getElementById(screenId).classList.add('active');
    
    if (screenId === 'screen-list') {
        renderBooks();
    }
}

// Отрисовка списка
function renderBooks() {
    const container = document.getElementById('bookList');
    container.innerHTML = '';
    
    books.forEach(book => {
        const div = document.createElement('div');
        div.className = 'card';
        div.innerHTML = `<strong>${book.title}</strong><br><span style="color:gray">${book.author}</span>`;
        // Передача данных: при клике передаем ID книги в функцию
        div.onclick = () => openDetail(book.id);
        container.appendChild(div);
    });
}

// Открытие деталей (передача данных между экранами)
function openDetail(id) {
    const book = books.find(b => b.id === id);
    document.getElementById('detailInfo').innerHTML = `
        <h3>${book.title}</h3>
        <p>Автор: ${book.author}</p>
        <p>ID в системе: ${book.id}</p>
    `;
    showScreen('screen-detail');
}

// Добавление книги
function addBook() {
    const title = document.getElementById('newTitle').value;
    const author = document.getElementById('newAuthor').value;
    
    if (title && author) {
        books.push({ id: books.length + 1, title: title, author: author });
        document.getElementById('newTitle').value = '';
        document.getElementById('newAuthor').value = '';
        showScreen('screen-list');
    } else {
        alert("Заполните все поля!");
    }
}

// Ждем загрузки Cordova
document.addEventListener('deviceready', () => {
    renderBooks();
}, false);
// Для тестирования в браузере (без телефона) вызываем сразу
document.addEventListener('DOMContentLoaded', () => {
    if (typeof cordova === 'undefined') renderBooks();
});