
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


// ---- Navegação entre páginas ----
function initializeNavigation() {
    const navLinks = document.querySelectorAll('.nav-link[data-page]'); // Seleciona apenas links com data-page
    const dropdownItems = document.querySelectorAll('.dropdown-item');

    // Links principais (Início, Usuários, etc.)
    navLinks.forEach(link => {
        link.addEventListener('click', function (e) {
            const targetPage = this.getAttribute('data-page');

            if (targetPage === "usuarios" || targetPage === "notificacoes") {
                return; // não intercepta o clique — permite que o link do Razor funcione normalmente
            }

            // Impede o redirecionamento padrão apenas para as páginas controladas via JS
            e.preventDefault();
            switchPage(targetPage);
        });
    });


    // Itens do submenu "Animais"
    dropdownItems.forEach(item => {
        item.addEventListener('click', function (e) {
            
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
    if (page === 'perdidos' || page === 'encontrados') {
        // Garantir que os cards sejam carregados/atualizados
        // Se a página for 'perdidos', carrega 'perdidos', se for 'encontrados', carrega 'encontrados'.
        loadAnimalCardsByType(page);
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
    card.className = 'animal-card card-detalhado';
    card.setAttribute('data-id', animal.id);
    card.setAttribute('data-type', type);

    const statusText = type === 'perdidos' ? 'Perdido' : 'Encontrado';
    const statusColor = type === 'perdidos' ? 'background:#dc3545' : 'background:#28a745';

    const especie = getEspecie ? getEspecie(animal.especie) : animal.especie;
    const porte = getPorte ? getPorte(animal.porte) : animal.porte;

    const fotoUrl = animal.foto
        ? `/${animal.foto}`
        : '/imagens/sem-foto-animal.png';

    card.innerHTML = `
        <img src="${fotoUrl}" class="card-img">

        <div class="card-body">
            <h3 class="card-title"><a href="#">${animal.nome}</a></h3>

            <p><strong>Tipo:</strong> ${especie}</p>
            <p><strong>Porte:</strong> ${porte}</p>
            <p><strong>Raça:</strong> ${animal.raca || 'Não informada'}</p>
            <p><strong>Cor:</strong> ${animal.cor || 'Não informada'}</p>
            <p><strong>Idade:</strong> ${animal.idade || 'Não informada'}</p>

            ${animal.ultimaLocalizacao || animal.localEncontrado ?
            `<p><strong>Localização:</strong> ${animal.ultimaLocalizacao || animal.localEncontrado}</p>` : ''}

            ${animal.dataDesaparecimento ?
            `<p><strong>Data de Desaparecimento:</strong> ${animal.dataDesaparecimento.substring(0, 10)}</p>` : ''}

            ${animal.dataEncontrado ?
            `<p><strong>Data Encontrado:</strong> ${animal.dataEncontrado.substring(0, 10)}</p>` : ''}

            <p><strong>Descrição:</strong> ${animal.descricao || 'Sem descrição'}</p>

            <p><strong>Status:</strong> 
                <span class="badge status-tag" style="${statusColor}; padding:6px 10px; border-radius:6px; color:white;">
                    ${statusText}
                </span>
            </p>

            <p><strong>Registrado por:</strong> ${animal.contato || 'Não informado'}</p>

            <div class="card-actions">
                <a class="details"><i class="fas fa-eye"></i> Detalhes</a>
                <a class="edit"><i class="fas fa-edit"></i> Editar</a>
                <a class="delete"><i class="fas fa-trash"></i> Excluir</a>
            </div>
        </div>
    `;

    // Clique abre o modal, como antes
    card.addEventListener('click', function () {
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
            <p><strong>Local:</strong> ${localizacao || 'Não informada'}</p>
            <p><strong>Data do ${dataLabel}:</strong> ${data}</p>
            <p><strong>Contato:</strong> ${animal.contato}</p>
        </div>
    `;

    modal.style.display = 'block';
}
document.addEventListener("DOMContentLoaded", function () {
    const btn = document.getElementById("btnLocalizar");
    const enderecoInput = document.getElementById("UltimaLocalizacaoInput");
    const latInput = document.getElementById("Latitude");
    const lngInput = document.getElementById("Longitude");

    // Verificação de segurança (mantida para garantir que os elementos existem)
    if (!btn || !enderecoInput || !latInput || !lngInput) {
        console.warn("Elemento(s) de localização não encontrado(s). Verifique os IDs.");
        if(btn) btn.disabled = true;
        return; 
    }

    btn.addEventListener("click", function () {
        if (navigator.geolocation) {
            btn.textContent = "Obtendo localização...";
            btn.disabled = true;

            navigator.geolocation.getCurrentPosition(
                function (pos) {
                    const lat = pos.coords.latitude;
                    const lng = pos.coords.longitude;

                    latInput.value = lat;
                    lngInput.value = lng;

                    // Chamada à API de geocodificação reversa do OpenStreetMap (Nominatim)
                    const url = `https://nominatim.openstreetmap.org/reverse?lat=${lat}&lon=${lng}&format=json`;

                    fetch(url)
                        .then(response => response.json())
                        .then(data => {
                            
                            // 🚀 INÍCIO DA NOVA LÓGICA PARA ENDEREÇO CURTO
                            const address = data.address;
                            
                            // Extrai componentes-chave, usando string vazia como fallback
                            const rua = address.road || '';
                            const numero = address.house_number ? `, N° ${address.house_number}` : '';
                            const bairro = address.suburb || address.neighbourhood || '';
                            const cidade = address.city || address.town || address.village || '';
                            const estado = address.state || '';
                            
                            // Monta a string principal: Rua e Número
                            let enderecoCurto = `${rua}${numero}`;
                            
                            // Adiciona bairro, cidade e estado se a rua foi encontrada, evitando duplicatas
                            if (rua) {
                                let partesAdicionais = [];
                                if (bairro) partesAdicionais.push(bairro);
                                if (cidade && cidade !== bairro) partesAdicionais.push(cidade);
                                if (estado && estado !== cidade) partesAdicionais.push(estado);
                                
                                if (partesAdicionais.length > 0) {
                                    enderecoCurto += `, ${partesAdicionais.join(', ')}`;
                                }
                            }
                            
                            // Fallback: Se o endereço curto ainda estiver vazio, usa o display_name (longo)
                            const enderecoFinal = enderecoCurto.trim() || data.display_name || `Lat: ${lat}, Lng: ${lng}`;
                            // 🚀 FIM DA NOVA LÓGICA

                            enderecoInput.value = enderecoFinal;
                            btn.textContent = "✅ Localização Obtida";
                        })
                        .catch(err => {
                            console.error("Erro ao buscar endereço:", err);
                            // Se falhar, usa as coordenadas no campo de endereço
                            enderecoInput.value = `Não foi possível obter o endereço. Coordenadas: ${lat}, ${lng}`;
                            btn.textContent = "❌ Erro ao buscar endereço";
                        })
                        .finally(() => {
                            btn.disabled = false;
                        });
                },
                function (err) {
                    alert("Erro ao obter localização: " + err.message);
                    btn.textContent = "📍 Obter minha localização";
                    btn.disabled = false;
                },
                { enableHighAccuracy: true, timeout: 5000, maximumAge: 0 }
            );
        } else {
            alert("Seu navegador não suporta geolocalização.");
        }
    });
});
