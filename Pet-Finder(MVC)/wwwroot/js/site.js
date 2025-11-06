// Dados de exemplo para animais perdidos e encontrados
/*const animaisData = {
    perdidos: [
        {
            id: 1,
            nome: "Rex",
            especie: "Cachorro",
            raca: "Labrador",
            porte: "Grande",
            cor: "Amarelo",
            idade: "3 anos",
            ultimaLocalizacao: "Jardim das Flores",
            dataDesaparecimento: "15/09/2025",
            contato: "(99) 99999-9999",
            descricao: "Cachorro muito brincalhão, usa coleira azul. Responde pelo nome Rex."
        },
        {
            id: 2,
            nome: "Mimi",
            especie: "Gato",
            raca: "Siamês",
            porte: "Pequeno",
            cor: "Branco e cinza",
            idade: "2 anos",
            ultimaLocalizacao: "Centro",
            dataDesaparecimento: "12/09/2025",
            contato: "(99) 88888-8888",
            descricao: "Gato tímido, mas carinhoso. Tem uma mancha cinza no focinho."
        },
        {
            id: 3,
            nome: "Bob",
            especie: "Cachorro",
            raca: "Vira-lata",
            porte: "Médio",
            cor: "Caramelo",
            idade: "4 anos",
            ultimaLocalizacao: "Parque Central",
            dataDesaparecimento: "10/09/2025",
            contato: "(99) 77777-7777",
            descricao: "Muito amigável, gosta de crianças. Estava sem coleira."
        }
    ],
    encontrados: [
        {
            id: 4,
            nome: "Luna",
            especie: "Cachorro",
            raca: "Poodle",
            porte: "Pequeno",
            cor: "Branco",
            idade: "5 anos",
            localEncontrado: "Avenida Principal",
            dataEncontrado: "18/09/2025",
            contato: "(99) 66666-6666",
            descricao: "Encontrada próxima ao shopping. Estava com coleira rosa."
        },
        {
            id: 5,
            nome: "Thor",
            especie: "Gato",
            raca: "Persa",
            porte: "Médio",
            cor: "Cinza",
            idade: "1 ano",
            localEncontrado: "Praça da Liberdade",
            dataEncontrado: "16/09/2025",
            contato: "(99) 55555-5555",
            descricao: "Gato muito tranquilo, encontrado dormindo no banco da praça."
        },
        {
            id: 6,
            nome: "Mel",
            especie: "Cachorro",
            raca: "Shih Tzu",
            porte: "Pequeno",
            cor: "Preto e branco",
            idade: "2 anos",
            localEncontrado: "Rua das Flores",
            dataEncontrado: "14/09/2025",
            contato: "(99) 44444-4444",
            descricao: "Muito dócil, estava perdida e assustada. Não tinha identificação."
        }
    ]
};*/

const animaisData = { perdidos: [], encontrados: [] };

document.addEventListener('DOMContentLoaded', async function () {
    await carregarDadosDosAnimais();
    initializeNavigation();
    initializeButtons();
    initializeModal();
    loadAnimalCards();
});

async function carregarDadosDosAnimais() {
    try {
        const [perdidosRes, encontradosRes] = await Promise.all([
            fetch('/Animal/GetPerdidos'),
            fetch('/Animal/GetEncontrados')
        ]);

        animaisData.perdidos = await perdidosRes.json();
        animaisData.encontrados = await encontradosRes.json();
    } catch (erro) {
        console.error('Erro ao carregar dados dos animais:', erro);
    }
}


// Elementos do DOM
let currentPage = 'home';
const modal = document.getElementById('animalModal');
const closeModal = document.querySelector('.close');

// Inicialização
document.addEventListener('DOMContentLoaded', function() {
    initializeNavigation();
    initializeButtons();
    initializeModal();
    loadAnimalCards();
});

// ---- Navegação entre páginas ----
function initializeNavigation() {
    const navLinks = document.querySelectorAll('.nav-link[data-page]'); // Seleciona apenas links com data-page
    const dropdownItems = document.querySelectorAll('.dropdown-item');

    // Links principais (Início, Usuários, etc.)
    navLinks.forEach(link => {
        link.addEventListener('click', function (e) {
            // Se o link tem data-page (e não é uma Tag Helper MVC), ele é tratado pelo JS
            e.preventDefault();
            const targetPage = this.getAttribute('data-page');
            switchPage(targetPage);
        });
    });

    // Itens do submenu "Animais"
    dropdownItems.forEach(item => {
        item.addEventListener('click', function (e) {
            e.preventDefault();
            const targetPage = this.getAttribute('data-page');
            switchPage(targetPage);
        });
    });
}

function switchPage(page) {
    // Esconder todas as seções
    document.querySelectorAll('.page-section').forEach(section => {
        section.classList.remove('active');
    });

    // Mostrar a seção da página selecionada
    const targetSection = document.getElementById(page);
    if (targetSection) {
        targetSection.classList.add('active');
    }

    // Atualizar cor ativa do menu
    document.querySelectorAll('.nav-link').forEach(link => link.classList.remove('active'));

    // Caso a aba venha do submenu "Animais"
    if (page === 'perdidos' || page === 'encontrados') {
        const animaisLink = document.querySelector('.dropdown > .nav-link');
        if (animaisLink) {
            animaisLink.classList.add('active');
        }
    } else {
        const activeLink = document.querySelector(`.nav-link[data-page="${page}"]`);
        if (activeLink) {
            activeLink.classList.add('active');
        }
    }

    currentPage = page;
}

// ---- Inicializar botões ----
function initializeButtons() {
    const loginBtn = document.getElementById('loginBtn');
    const registerBtn = document.getElementById('registerBtn');
    const searchBtn = document.getElementById('searchBtn');
    const searchInput = document.getElementById('searchInput');
    const learnMoreBtn = document.getElementById('learnMoreBtn');
    const recentCasesBtn = document.getElementById('recentCasesBtn');
    const ctaBtn = document.getElementById('ctaBtn');

    if (loginBtn) loginBtn.addEventListener('click', () => alert('Redirecionando para a página de login...'));
    if (registerBtn) registerBtn.addEventListener('click', () => alert('Redirecionando para a página de cadastro...'));

    if (searchBtn) {
        searchBtn.addEventListener('click', performSearch);
    }

    if (searchInput) {
        searchInput.addEventListener('keypress', function(e) {
            if (e.key === 'Enter') {
                performSearch();
            }
        });
    }

    if (learnMoreBtn) {
        learnMoreBtn.addEventListener('click', () => alert('Redirecionando para a página sobre o projeto...'));
    }

    if (recentCasesBtn) {
        recentCasesBtn.addEventListener('click', () => switchPage('perdidos'));
    }

    if (ctaBtn) {
        ctaBtn.addEventListener('click', () => alert('Redirecionando para a página de cadastro...'));
    }
}

// ---- Busca ----
function performSearch() {
    const searchInput = document.getElementById('searchInput');
    const searchTerm = searchInput ? searchInput.value.trim() : '';
    if (searchTerm !== '') {
        alert(`Buscando por: ${searchTerm}`);
        // Aqui entrará a lógica de busca real futuramente
    }
}

// ---- Carregar cards de animais ----
function loadAnimalCards() {
    loadAnimalCardsByType('perdidos');
    loadAnimalCardsByType('encontrados');
}

function loadAnimalCardsByType(type) {
    const grid = document.getElementById(`${type}Grid`);
    const animais = animaisData[type];

    if (!grid) return;

    grid.innerHTML = '';

    animais.forEach(animal => {
        const card = createAnimalCard(animal, type);
        grid.appendChild(card);
    });
}

function createAnimalCard(animal, type) {
    const card = document.createElement('div');
    card.className = 'animal-card';
    card.setAttribute('data-id', animal.id);
    card.setAttribute('data-type', type);

    const statusText = type === 'perdidos' ? 'Perdido' : 'Encontrado';
    const statusClass = type === 'perdidos' ? 'status-perdido' : 'status-encontrado';
    const localizacao = type === 'perdidos' ? animal.ultimaLocalizacao : animal.localEncontrado;

    const fotoUrl = animal.foto
        ? `/${animal.foto}`
        : '/imagens/sem-foto-animal.png';

    card.innerHTML = `
        <div class="animal-image">
            <img src="${fotoUrl}" alt="${animal.nome}" class="animal-foto" />
        </div>
        <div class="animal-info">
            <h3>${animal.nome}</h3>
            <div class="animal-details">
                <div class="animal-detail">
                    <i class="fas fa-paw"></i>
                    <span>${animal.especie}</span>
                </div>
                <div class="animal-detail">
                    <i class="fas fa-ruler-combined"></i>
                    <span>${animal.porte}</span>
                </div>
                <div class="animal-detail">
                    <i class="fas fa-palette"></i>
                    <span>${animal.cor}</span>
                </div>
            </div>
            <span class="animal-status ${statusClass}">${statusText}</span>
            <div class="animal-location">
                <i class="fas fa-map-marker-alt"></i>
                <span>${localizacao}</span>
            </div>
        </div>
    `;

    card.addEventListener('click', function() {
        openAnimalModal(animal, type);
    });

    return card;
}

    // ---- Clicar na logo volta para a página inicial ----
document.addEventListener('DOMContentLoaded', function () {
    const logoLink = document.querySelector('.logo');
    if (logoLink) {
        logoLink.addEventListener('click', function (e) {
            e.preventDefault();
            // Redireciona para a rota principal (Home/Index)
            window.location.href = '/';
        });
    }
});

// ---- Modal ----
function initializeModal() {
    if (!modal || !closeModal) return;

    closeModal.addEventListener('click', function() {
        modal.style.display = 'none';
    });

    window.addEventListener('click', function(e) {
        if (e.target === modal) {
            modal.style.display = 'none';
        }
    });
}

function openAnimalModal(animal, type) {
    const modalBody = document.getElementById('modalBody');
    if (!modalBody) return;

    const statusText = type === 'perdidos' ? 'Perdido' : 'Encontrado';
    const localizacao = type === 'perdidos' ? animal.ultimaLocalizacao : animal.localEncontrado;
    const data = type === 'perdidos' ? animal.dataDesaparecimento : animal.dataEncontrado;
    const dataLabel = type === 'perdidos' ? 'Desaparecimento' : 'Encontrado';
    const fotoUrl = animal.foto ? `/${animal.foto}` : '/imagens/sem-foto-animal.png';

    modalBody.innerHTML = `
        <h2>${animal.nome}</h2>
        <div style="display: flex; align-items: center; gap: 15px; margin: 20px 0;">
            <img src="${fotoUrl}" alt="${animal.nome}"
                style="width: 120px; height: 120px; border-radius: 10px; object-fit: cover; box-shadow: 0 0 8px rgba(0,0,0,0.15);">

            <div>
            <div>
                <span class="animal-status ${type === 'perdidos' ? 'status-perdido' : 'status-encontrado'}" style="font-size: 1rem;">
                    ${statusText}
                </span>
                <p style="margin-top: 10px; color: var(--gray-color);">${animal.descricao}</p>
            </div>
        </div>
        <div class="modal-animal-details">
            <p><strong>Espécie:</strong> ${animal.especie}</p>
            <p><strong>Raça:</strong> ${animal.raca}</p>
            <p><strong>Porte:</strong> ${animal.porte}</p>
            <p><strong>Cor:</strong> ${animal.cor}</p>
            <p><strong>Idade:</strong> ${animal.idade}</p>
            <p><strong>Local:</strong> ${localizacao}</p>
            <p><strong>Data do ${dataLabel}:</strong> ${data}</p>
            <p><strong>Contato:</strong> ${animal.contato}</p>
        </div>
    `;

    modal.style.display = 'block';
}
