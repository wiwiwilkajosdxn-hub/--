const form = document.getElementById('bookForm');
const msg = document.getElementById('msg');

function loadBooks() {
  fetch('api.php?action=list')
    .then(r => r.json())
    .then(data => {
      const tbody = document.querySelector('#bookTable tbody');
      tbody.innerHTML = '';
      data.forEach(b => {
        const tr = document.createElement('tr');
        tr.innerHTML = `<td>${b.id}</td><td>${b.title}</td><td>${b.author}</td>
                        <td>${b.issued ? 'Выдана' : 'Свободна'}</td>`;
        tbody.appendChild(tr);
      });
    });
}

form.addEventListener('submit', e => {
  e.preventDefault();
  const title = document.getElementById('title').value.trim();
  const author = document.getElementById('author').value.trim();
  if (!title || !author) {
    msg.textContent = 'Заполните все поля!';
    msg.style.color = 'red';
    return;
  }
  fetch('api.php?action=add', {
    method: 'POST',
    headers: {'Content-Type': 'application/json'},
    body: JSON.stringify({title, author})
  })
  .then(r => r.json())
  .then(() => { msg.textContent = 'Книга добавлена'; msg.style.color = '#27ae60'; loadBooks(); form.reset(); });
});

loadBooks();