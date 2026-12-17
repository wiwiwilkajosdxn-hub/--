<?php
// api.php
header('Content-Type: application/json; charset=utf-8');

$pdo = new PDO('mysql:host=localhost;dbname=library;charset=utf8', 'root', '');
$pdo->setAttribute(PDO::ATTR_ERRMODE, PDO::ERRMODE_EXCEPTION);

$action = $_GET['action'] ?? '';

if ($action === 'list') {
    $stmt = $pdo->query('SELECT id, title, author, issued FROM books');
    echo json_encode($stmt->fetchAll(PDO::FETCH_ASSOC));
    exit;
}

if ($action === 'add') {
    $data = json_decode(file_get_contents('php://input'), true);
    if (empty($data['title']) || empty($data['author'])) {
        http_response_code(400);
        echo json_encode(['error' => 'Заполните поля']);
        exit;
    }
    $stmt = $pdo->prepare('INSERT INTO books(title, author, issued) VALUES(?, ?, 0)');
    $stmt->execute([$data['title'], $data['author']]);
    echo json_encode(['ok' => true]);
    exit;
}

http_response_code(404);
echo json_encode(['error' => 'Неизвестное действие']);