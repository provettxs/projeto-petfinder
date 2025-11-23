const animaisData = { perdidos: [], encontrados: [] };

document.addEventListener('DOMContentLoaded', async () => {
    await carregarDadosDosAnimais();
    initializeNavigation();
    initializeButtons();
    initializeModal();
    initializeLogoRedirect();
    loadAnimalCards();
});

// 🔹 Carregar dados do servidor

async function carregarDadosDosAnimais() {
    try {
        const rotas = ['/Animal/GetPerdidos', '/Animal/GetEncontrados'];
        const [perdidosRes, encontradosRes] = await Promise.all(rotas.map(url => fetch(url)));

        animaisData.perdidos = await perdidosRes.json();
        animaisData.encontrados = await encontradosRes.json();
    } catch (error) {
        console.error('Erro ao carregar dados dos animais:', error);
    }
}

// 🔹 Navegação

function initializeNavigation() {
    const navLinks = document.querySelectorAll('.nav-link[data-page]');
    const dropdownItems = document.querySelectorAll('.dropdown-item[data-page]');

    navLinks.forEach(link => {
        link.addEventListener('click', e => {
            const page = link.dataset.page;

            if (page === 'usuarios' || page === 'notificacoes') return;

            e.preventDefault();
            switchPage(page);
        });
    });

    dropdownItems.forEach(item => {
        item.addEventListener('click', () => switchPage(item.dataset.page));
    });
}

function switchPage(page) {
    document.querySelectorAll('.page-section')
        .forEach(sec => sec.classList.remove('active'));

    const section = document.getElementById(page);
    if (section) section.classList.add('active');

    if (['perdidos', 'encontrados'].includes(page)) {
        loadAnimalCardsByType(page);
    }

    document.querySelectorAll('.nav-link').forEach(l => l.classList.remove('active'));

    const activeLink = document.querySelector(`.nav-link[data-page="${page}"]`);
    if (activeLink) activeLink.classList.add('active');

    if (['perdidos', 'encontrados'].includes(page)) {
        const animaisMenu = document.querySelector('.dropdown > .nav-link');
        if (animaisMenu) animaisMenu.classList.add('active');
    }
}

// 🔹 Botões
function initializeButtons() {
    const btnActions = [
        { id: 'registerBtn', action: () => alert('Redirecionando para cadastro...') },
        { id: 'learnMoreBtn', action: () => alert('Redirecionando para página sobre...') },
        { id: 'recentCasesBtn', action: () => window.location.href = '/Animal/Index' }
    ];

    btnActions.forEach(({ id, action }) => {
        const btn = document.getElementById(id);
        if (btn) btn.addEventListener('click', action);
    });

    const saibaMaisBtn = document.getElementById('saibaMaisBtn');

    if (saibaMaisBtn) {
        saibaMaisBtn.addEventListener('click', (e) => {
            e.preventDefault();
            scrollToSmoothly(document.getElementById("featuresSection"), 800);
        });
    }

    // Função de rolagem suave customizada
    function scrollToSmoothly(target, duration) {
        const targetY = target.getBoundingClientRect().top + window.pageYOffset;
        const startY = window.pageYOffset;
        const diff = targetY - startY;
        let start;

        function step(timestamp) {
            if (!start) start = timestamp;
            const time = timestamp - start;
            const percent = Math.min(time / duration, 1);

            window.scrollTo(0, startY + diff * easeInOutQuad(percent));

            if (time < duration) {
                requestAnimationFrame(step);
            }
        }

        requestAnimationFrame(step);
    }

    // Curva de aceleração suave
    function easeInOutQuad(t) {
        return t < 0.5 ? 2 * t * t : -1 + (4 - 2 * t) * t;
    }


    const searchBtn = document.getElementById('searchBtn');
    const searchInput = document.getElementById('searchInput');

    if (searchBtn) searchBtn.addEventListener('click', performSearch);
    if (searchInput) {
        searchInput.addEventListener('keypress', e => {
            if (e.key === 'Enter') performSearch();
        });
    }
}

const footerPerdidos = document.getElementById('footerPerdidos');
const footerEncontrados = document.getElementById('footerEncontrados');

if (footerPerdidos) {
    footerPerdidos.addEventListener('click', () => {
        window.location.href = '/Animal/Perdidos';
    });
}

if (footerEncontrados) {
    footerEncontrados.addEventListener('click', () => {
        window.location.href = '/Animal/Encontrados';
    });
}

// 🔹 Busca

function performSearch() {
    const input = document.getElementById('searchInput');
    const termo = input?.value.trim().toLowerCase();

    if (!termo) return;

    // Junta todos os animais registrados
    const todosAnimais = [...animaisData.perdidos, ...animaisData.encontrados];

    // Verifica se o nome existe
    const existe = todosAnimais.some(animal =>
        animal.nome?.toLowerCase() === termo
    );

    if (existe) {
        // Redireciona para página principal dos animais
        window.location.href = "/Animal/Index";
    } else {
        // Abre o modal de erro
        abrirModalBuscaErro(
            "Nome de animal digitado não registrado ainda. Digite um nome de animal válido que já foi registrado."
        );
    }
}


// 🔹 Cards de animais

function loadAnimalCards() {
    ['perdidos', 'encontrados'].forEach(loadAnimalCardsByType);
}

function loadAnimalCardsByType(type) {
    const grid = document.getElementById(`${type}Grid`);
    if (!grid) return;

    grid.innerHTML = '';

    animaisData[type].forEach(animal => {
        grid.appendChild(createAnimalCard(animal, type));
    });
}

function createAnimalCard(animal, type) {
    const card = document.createElement('div');
    card.className = 'animal-card card-detalhado';

    const status = {
        text: type === 'perdidos' ? 'Perdido' : 'Encontrado',
        color: type === 'perdidos' ? '#dc3545' : '#28a745'
    };

    const foto = animal.foto ? `/${animal.foto}` : '/imagens/sem-foto-animal.png';

    card.innerHTML = `
        <img src="${foto}" class="card-img">
        <div class="card-body">
            <h3 class="card-title">${animal.nome}</h3>

            <p><strong>Tipo:</strong> ${animal.especie}</p>
            <p><strong>Porte:</strong> ${animal.porte}</p>
            <p><strong>Raça:</strong> ${animal.raca || 'Não informada'}</p>
            <p><strong>Cor:</strong> ${animal.cor || 'Não informada'}</p>
            <p><strong>Idade:</strong> ${animal.idade || 'Não informada'}</p>

            ${montarLocalizacao(animal)}
            ${montarDatas(animal, type)}

            <p><strong>Descrição:</strong> ${animal.descricao || 'Sem descrição'}</p>

            <p><strong>Status:</strong> 
                <span class="badge status-tag" style="background:${status.color}">${status.text}</span>
            </p>

            <p><strong>Registrado por:</strong> ${animal.contato || 'Não informado'}</p>

            <div class="card-actions">
                <a class="details"><i class="fas fa-eye"></i> Detalhes</a>
                <a class="edit"><i class="fas fa-edit"></i> Editar</a>
                <a class="delete"><i class="fas fa-trash"></i> Excluir</a>
            </div>
        </div>
    `;

    card.addEventListener('click', () => openAnimalModal(animal, type));

    return card;
}

function montarLocalizacao(animal) {
    const local = animal.ultimaLocalizacao || animal.localEncontrado;
    return local ? `<p><strong>Localização:</strong> ${local}</p>` : '';
}

function montarDatas(animal, type) {
    const data = type === 'perdidos' ? animal.dataDesaparecimento : animal.dataEncontrado;
    if (!data) return '';

    const label = type === 'perdidos' ? 'Data de Desaparecimento' : 'Data Encontrado';
    return `<p><strong>${label}:</strong> ${data.substring(0, 10)}</p>`;
}

// 🔹 Logo → Home

function initializeLogoRedirect() {
    const logo = document.querySelector('.logo');
    if (logo) {
        logo.addEventListener('click', e => {
            e.preventDefault();
            window.location.href = '/';
        });
    }
}

// 🔹 Modal

function initializeModal() {
    const modal = document.getElementById('animalModal');
    const close = document.querySelector('.close');
    if (!modal || !close) return;

    close.addEventListener('click', () => modal.style.display = 'none');
    window.addEventListener('click', e => {
        if (e.target === modal) modal.style.display = 'none';
    });
}

function openAnimalModal(animal, type) {
    const modalBody = document.getElementById('modalBody');
    const modal = document.getElementById('animalModal');
    if (!modalBody || !modal) return;

    const foto = animal.foto ? `/${animal.foto}` : '/imagens/sem-foto-animal.png';
    const status = type === 'perdidos' ? 'Perdido' : 'Encontrado';
    const local = type === 'perdidos' ? animal.ultimaLocalizacao : animal.localEncontrado;
    const data = type === 'perdidos' ? animal.dataDesaparecimento : animal.dataEncontrado;

    modalBody.innerHTML = `
        <h2>${animal.nome}</h2>
        <div class="modal-animal-container">
            <img src="${foto}" alt="${animal.nome}" class="modal-img">
            <div>
                <span class="animal-status status-${type}">${status}</span>
                <p>${animal.descricao}</p>
            </div>
        </div>
        <div class="modal-animal-details">
            <p><strong>Espécie:</strong> ${animal.especie}</p>
            <p><strong>Raça:</strong> ${animal.raca}</p>
            <p><strong>Porte:</strong> ${animal.porte}</p>
            <p><strong>Cor:</strong> ${animal.cor}</p>
            <p><strong>Idade:</strong> ${animal.idade}</p>
            <p><strong>Local:</strong> ${local || 'Não informado'}</p>
            <p><strong>Data:</strong> ${data || 'Não informada'}</p>
            <p><strong>Contato:</strong> ${animal.contato}</p>
        </div>
    `;

    modal.style.display = 'block';
}

// 🔹 Modal de Erro da Pesquisa de Busca

function abrirModalBuscaErro(msg) {
    const modal = document.getElementById("searchErrorModal");
    const msgBox = document.getElementById("searchErrorMsg");
    const closeBtn = document.getElementById("closeSearchError");

    if (!modal || !msgBox || !closeBtn) {
        console.error("Modal de busca não encontrado no HTML.");
        return;
    }

    msgBox.textContent = msg;
    modal.style.display = "block";

    closeBtn.onclick = () => modal.style.display = "none";

    window.onclick = (e) => {
        if (e.target === modal) modal.style.display = "none";
    };
}

// Módulo de Geolocalização

(function initGeolocationModule() {
    const btn = document.getElementById("btnLocalizar");
    const enderecoInput = document.getElementById("UltimaLocalizacaoInput");
    const latInput = document.getElementById("Latitude");
    const lngInput = document.getElementById("Longitude");

    if (!btn || !enderecoInput || !latInput || !lngInput) {
        console.warn("Geolocation: elemento(s) não encontrado(s). Verifique os IDs: btnLocalizar, UltimaLocalizacaoInput, Latitude, Longitude");
        if (btn) btn.disabled = true;
        return;
    }

    btn.addEventListener("click", async function () {
        if (!('geolocation' in navigator)) {
            alert("Geolocalização não suportada pelo navegador.");
            return;
        }

        // UI feedback inicial
        btn.disabled = true;
        const originalText = btn.textContent;
        btn.textContent = "Obtendo localização…";

        try {
            const { latitude, longitude } = await getCurrentPositionAsync({ enableHighAccuracy: true, timeout: 10000 });
            latInput.value = latitude;
            lngInput.value = longitude;

            // tenta obter endereço via reverse geocoding
            const endereco = await reverseGeocodeWithTimeout(latitude, longitude, 10000);
            enderecoInput.value = endereco;
            btn.textContent = "✅ Localização obtida";
        } catch (err) {
            console.error("Geolocation error:", err);
            handleGeolocationError(err, btn, originalText, enderecoInput, latInput, lngInput);
        } finally {
            // reabilita depois de curto intervalo para evitar cliques repetidos imediatos
            setTimeout(() => {
                btn.disabled = false;
                btn.textContent = originalText;
            }, 1200);
        }
    });

    // ------------ Helpers ------------
    function getCurrentPositionAsync(options = {}) {
        return new Promise((resolve, reject) => {
            const success = pos => resolve({
                latitude: pos.coords.latitude,
                longitude: pos.coords.longitude
            });
            const failure = err => reject(err);
            navigator.geolocation.getCurrentPosition(success, failure, options);
        });
    }

    async function reverseGeocodeWithTimeout(lat, lon, timeoutMs = 10000) {
        const controller = new AbortController();
        const id = setTimeout(() => controller.abort(), timeoutMs);

        // Nominatim URL (uso padrão; não exponha chaves aqui)
        const url = `https://nominatim.openstreetmap.org/reverse?lat=${encodeURIComponent(lat)}&lon=${encodeURIComponent(lon)}&format=json&addressdetails=1`;

        try {
            const res = await fetch(url, {
                method: 'GET',
                signal: controller.signal,
                headers: {
                    'Accept': 'application/json'
                    // NOTE: can't set User-Agent from browser; Nominatim tolera requisições com Referer
                }
            });

            clearTimeout(id);

            if (!res.ok) {
                throw new Error(`Reverse geocode failed (status ${res.status})`);
            }

            const data = await res.json();

            // Extrai endereço curto (mesma lógica que você já tinha, mas aqui garantimos fallback)
            const address = data.address || {};
            const rua = address.road || '';
            const numero = address.house_number ? `, N° ${address.house_number}` : '';
            const bairro = address.suburb || address.neighbourhood || '';
            const cidade = address.city || address.town || address.village || '';
            const estado = address.state || '';

            let enderecoCurto = `${rua}${numero}`.trim();
            if (rua) {
                const adicionais = [];
                if (bairro) adicionais.push(bairro);
                if (cidade && cidade !== bairro) adicionais.push(cidade);
                if (estado && estado !== cidade) adicionais.push(estado);
                if (adicionais.length) enderecoCurto += `, ${adicionais.join(', ')}`;
            }

            const final = enderecoCurto || data.display_name || `Lat: ${lat}, Lng: ${lon}`;
            return final;
        } catch (err) {
            clearTimeout(id);
            // Se abort (timeout), lança com propriedade para o handler distinguir
            if (err.name === 'AbortError') throw new Error('timeout');
            throw err;
        }
    }

    function handleGeolocationError(err, btn, originalText, enderecoInput, latInput, lngInput) {
        // Mensagens amigáveis ao usuário
        if (err.code === 1 || err.message?.toLowerCase().includes('permission')) {
            alert("Permissão negada para localização. Permita a localização nas configurações do navegador e tente novamente.");
        } else if (err.code === 2) {
            alert("Posição não disponível. Verifique o sinal de GPS / redes.");
        } else if (err.code === 3 || err.message === 'timeout') {
            alert("Tempo esgotado ao obter localização. Tente novamente (ou aumente o timeout).");
        } else {
            // erro de fetch, CORS, rede, etc.
            alert("Falha ao obter endereço por geocodificação reversa. Verifique a conexão ou tente novamente.");
        }

        // Opcional: preencher campos com coordenadas ou mensagem de fallback
        if (!latInput.value || !lngInput.value) {
            latInput.value = latInput.value || '';
            lngInput.value = lngInput.value || '';
        }
        enderecoInput.value = enderecoInput.value || 'Não foi possível obter o endereço';

        if (navigator.geolocation) {
            navigator.geolocation.getCurrentPosition(function (pos) {
                const userLat = pos.coords.latitude;
                const userLng = pos.coords.longitude;

                // traçar rota
                L.Routing.control({
                    waypoints: [
                        L.latLng(userLat, userLng),
                        L.latLng(lat, lng)
                    ],
                    routeWhileDragging: false
                }).addTo(map);
            });
        }

    }

})();

