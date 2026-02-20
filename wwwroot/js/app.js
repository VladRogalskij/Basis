/* --- 1. ДАНІ --- */
const quizData = {
    math: { title: "Математика", color: "var(--color-math)", icon: "➗", theory: "Множення - це додавання.", questions: [{ q: "5 + 5?", a: ["10", "15", "20"], correct: 0, explain: "5 + 5 = 10" }, { q: "2 * 3?", a: ["5", "6", "8"], correct: 1, explain: "2 + 2 + 2 = 6" }] },
    ukr: { title: "Укр. Мова", color: "var(--color-ukr)", icon: "📚", theory: "Іменник - Хто? Що?", questions: [{ q: "Хто?", a: ["Стіл", "Кіт", "Сонце"], correct: 1, explain: "Кіт - живий" }, { q: "Антонім до Білий?", a: ["Сірий", "Чорний", "Світлий"], correct: 1, explain: "Чорний - протилежне" }] },
    eng: { title: "English", color: "var(--color-eng)", icon: "🇬🇧", theory: "Red - червоний.", questions: [{ q: "Dog?", a: ["Кіт", "Пес", "Миша"], correct: 1, explain: "Dog is Dog" }, { q: "Red?", a: ["Синій", "Жовтий", "Червоний"], correct: 2, explain: "Red is Red" }] },
    geo: { title: "Географія", color: "var(--color-geo)", icon: "🌍", theory: "Земля кругла.", questions: [{ q: "Столиця?", a: ["Львів", "Київ", "Одеса"], correct: 1, explain: "Київ - столиця" }] },
    it: { title: "IT", color: "var(--color-it)", icon: "💻", theory: "ПК - це машина.", questions: [{ q: "Ввід?", a: ["Мишка", "Клавіатура"], correct: 1, explain: "Клавіатура має літери" }] },
    nature: { title: "Природа", color: "var(--color-nature)", icon: "🌿", theory: "Кисень від дерев.", questions: [{ q: "Сплячка?", a: ["Заєць", "Ведмідь"], correct: 1, explain: "Ведмідь спить" }] },
    logic: { title: "Логіка", color: "var(--color-logic)", icon: "🧩", theory: "Думай.", questions: [{ q: "Зайве?", a: ["Яблуко", "М'яч", "Груша"], correct: 1, explain: "М'яч не їдять" }] }
};

let userStats = {
    name: "Гість", // Додали ім'я
    coins: 100, level: 1, hearts: 5, maxHearts: 5, inventory: [], history: []
};

let currentQuizState = { categoryKey: null, qIndex: 0 };
const app = document.getElementById('app');

/* --- ФУНКЦІЇ АВТОРИЗАЦІЇ (НОВЕ) --- */
function registerUser() {
    const input = document.getElementById('username-input');
    const name = input.value.trim();

    if (name.length < 2) {
        alert("Введи хоча б 2 літери!");
        return;
    }

    // Зберігаємо ім'я
    userStats.name = name;

    // Оновлюємо інтерфейс
    document.getElementById('nav-username').textContent = name;

    // Ховаємо вікно реєстрації
    document.getElementById('auth-overlay').style.display = 'none';
    document.getElementById('app-container').classList.remove('blur-content');

    playSound('correct');
}

/* --- СТАНДАРТНІ ФУНКЦІЇ --- */
function playSound(type) {
    const s = document.getElementById(`sound-${type}`);
    if (s) { s.currentTime = 0; s.volume = 0.3; s.play().catch(() => { }); }
}

function updateHeader() {
    let h = ""; for (let i = 0; i < userStats.maxHearts; i++) h += i < userStats.hearts ? "❤️" : "🖤";
    document.getElementById('hearts-display').textContent = h;
    document.getElementById('user-coins-display').textContent = `💰 ${userStats.coins}`;
}

function showHome() {
    updateHeader();
    app.innerHTML = `
                <div class="glass-card anim-pop" style="text-align: center;">
                    <h1>🚀 Привіт, ${userStats.name}!</h1>
                    <p style="color: var(--text-muted)">Обирай предмет та починай гру!</p>
                </div>
                <div class="shop-grid"> 
                    ${Object.keys(quizData).map(key => `
                        <div class="glass-card shop-item" onclick="initQuiz('${key}')" style="border-bottom: 5px solid ${quizData[key].color}">
                            <div style="font-size: 3.5rem; margin-bottom: 10px;">${quizData[key].icon}</div>
                            <h3 style="color: ${quizData[key].color}">${quizData[key].title}</h3>
                        </div>`).join('')}
                </div>`;
}

function showShop() {
    updateHeader();
    app.innerHTML = `
                <div class="glass-card anim-pop" style="text-align: center;">
                    <h2 style="color: #ffd700;">🛒 Магазин</h2>
                    <p>Твої монети: ${userStats.coins}</p>
                </div>
                <div class="shop-grid">
                    <div class="glass-card shop-item">
                        <div style="font-size: 3rem;">❤️</div>
                        <h3>Повне здоров'я</h3>
                        <div style="color: #ffd700; font-weight:bold; margin:10px;">100 💰</div>
                        <button class="glass-button" onclick="buy('heart', 100)">Купити</button>
                    </div>
                    <div class="glass-card shop-item">
                        <div style="font-size: 3rem;">👾</div>
                        <h3>Кібер-Аватар</h3>
                        <div style="color: #ffd700; font-weight:bold; margin:10px;">500 💰</div>
                        <button class="glass-button" onclick="buy('skin', 500)" ${userStats.inventory.includes('skin') ? 'disabled' : ''}>
                            ${userStats.inventory.includes('skin') ? 'Куплено' : 'Купити'}
                        </button>
                    </div>
                </div>`;
}

function buy(item, price) {
    if (userStats.coins < price) return alert("Мало монет!");
    if (item === 'heart') { if (userStats.hearts >= 5) return alert("Життя повні!"); userStats.hearts = 5; }
    if (item === 'skin') userStats.inventory.push('skin');
    userStats.coins -= price; playSound('correct'); confetti({ particleCount: 50, spread: 60, origin: { y: 0.6 } }); showShop();
}

function showProfile() {
    const hasSkin = userStats.inventory.includes('skin');
    const historyHTML = userStats.history.map(h => `
                <div class="history-item ${h.correct ? 'correct' : 'wrong'}">
                    <span>${h.text}</span><span>${h.correct ? '✅' : '❌'}</span>
                </div>`).join('');

    app.innerHTML = `
                <div class="profile-grid anim-pop">
                    <div class="left-col">
                        <div class="glass-card">
                            <h3 style="margin-bottom:15px; text-align:center;">📊 Успішність</h3>
                            <div class="stat-bar" style="background: var(--color-math); color: #333;"><span>Математика</span><span>78%</span></div>
                            <div class="stat-bar" style="background: var(--color-ukr); color: #fff;"><span>Укр. Мова</span><span>92%</span></div>
                        </div>
                    </div>
                    <div class="right-col">
                        <div class="glass-card" style="text-align: center;">
                            <div style="display:flex; flex-direction:column; align-items:center;">
                                <div class="avatar-img ${hasSkin ? 'premium' : ''}">${hasSkin ? '👾' : '😎'}</div>
                                <h2>${userStats.name}</h2>
                                <p style="color:var(--text-muted)">Рівень ${userStats.level}</p>
                            </div>
                            <div style="display:flex; justify-content:space-around; background:rgba(0,0,0,0.2); padding:15px; border-radius:15px; margin-top:15px;">
                                <div><strong>${userStats.coins}</strong><br><small>Монет</small></div>
                                <div><strong>${userStats.history.length}</strong><br><small>Відповідей</small></div>
                            </div>
                        </div>
                        <div class="glass-card">
                            <h3 style="margin-bottom:15px;">Історія</h3>
                            <div class="history-list">${historyHTML.length ? historyHTML : '<p style="text-align:center; opacity:0.5">Пусто...</p>'}</div>
                        </div>
                    </div>
                </div>`;
}

function initQuiz(key) {
    if (userStats.hearts <= 0) return alert("💔 Немає життів! Купи в магазині."), showShop();
    currentQuizState.categoryKey = key; currentQuizState.qIndex = 0;
    const cat = quizData[key];
    app.innerHTML += `
                <div class="modal-overlay">
                    <div class="modal-content anim-pop">
                        <h2 style="color:${cat.color}">📚 ${cat.title}</h2>
                        <div style="background:rgba(255,255,255,0.1); padding:15px; border-radius:15px; margin:20px 0; text-align:left;">${cat.theory}</div>
                        <button class="glass-button" style="width:100%; justify-content:center; background:${cat.color};" onclick="startQuiz()">Почати!</button>
                        <button class="glass-button" style="width:100%; justify-content:center; margin-top:10px;" onclick="document.querySelector('.modal-overlay').remove()">Скасувати</button>
                    </div>
                </div>`;
}

function startQuiz() { document.querySelector('.modal-overlay').remove(); renderQuestion(); }

function renderQuestion() {
    const key = currentQuizState.categoryKey; const idx = currentQuizState.qIndex; const questions = quizData[key].questions;
    if (idx >= questions.length) return finishQuiz();
    const q = questions[idx];
    app.innerHTML = `
                <div class="glass-card quiz-container anim-pop">
                    <h2 style="color:${quizData[key].color}">${quizData[key].title}</h2>
                    <div style="font-size:1.5rem; font-weight:bold; margin:25px 0;">${q.q}</div>
                    <div>${q.a.map((opt, i) => `<button class="option-btn" onclick="handleAnswer(this, ${i})">${opt}</button>`).join('')}</div>
                </div>`;
}

window.handleAnswer = function (btn, selectedIdx) {
    const key = currentQuizState.categoryKey; const idx = currentQuizState.qIndex; const q = quizData[key].questions[idx];
    const correctIdx = q.correct;
    document.querySelectorAll('.option-btn').forEach(b => b.disabled = true);
    const isCorrect = (selectedIdx === correctIdx);
    userStats.history.unshift({ text: q.q, correct: isCorrect }); if (userStats.history.length > 5) userStats.history.pop();

    if (isCorrect) {
        btn.classList.add('correct'); playSound('correct'); userStats.coins += 10;
        setTimeout(() => { currentQuizState.qIndex++; renderQuestion(); }, 1000);
    } else {
        btn.classList.add('wrong'); document.querySelectorAll('.option-btn')[correctIdx].classList.add('correct');
        playSound('wrong'); userStats.hearts--; updateHeader();
        if (userStats.hearts <= 0) { setTimeout(() => { alert("Game Over!"); showHome(); }, 500); return; }
        setTimeout(() => {
            const modal = document.createElement('div'); modal.className = 'modal-overlay';
            modal.innerHTML = `<div class="modal-content anim-pop"><h2 style="color:var(--wrong)">Помилка!</h2><p>${q.explain}</p><button class="glass-button" onclick="this.closest('.modal-overlay').remove(); currentQuizState.qIndex++; renderQuestion();">Далі</button></div>`;
            document.body.appendChild(modal);
        }, 800);
    }
};

function finishQuiz() {
    playSound('win'); confetti(); userStats.coins += 50; updateHeader();
    app.innerHTML = `<div class="glass-card anim-pop" style="text-align:center; padding:40px;"><div style="font-size:5rem;">🎉</div><h2>Молодець!</h2><p>Урок пройдено.</p><button class="glass-button" style="width:100%; justify-content:center; margin-top:20px;" onclick="showHome()">В меню</button></div>`;
}

showHome();