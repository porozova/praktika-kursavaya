// Улучшение UX и функциональности

(function() {
    'use strict';

    // Инициализация при загрузке страницы
    document.addEventListener('DOMContentLoaded', function() {
        initTableSearch();
        initFormValidation();
        initDeleteConfirmations();
        initTooltips();
        initAnimations();
        initDateInputs();
    });

    // Поиск в таблицах
    function initTableSearch() {
        const tables = document.querySelectorAll('table');
        
        tables.forEach(table => {
            // Проверяем, есть ли уже поле поиска
            if (table.previousElementSibling && table.previousElementSibling.classList.contains('search-box')) {
                return;
            }

            // Создаем контейнер для поиска
            const searchContainer = document.createElement('div');
            searchContainer.className = 'search-box mb-3';
            searchContainer.innerHTML = `
                <div class="position-relative">
                    <i class="bi bi-search search-icon"></i>
                    <input type="text" class="form-control" placeholder="Поиск в таблице..." id="search-${table.id || Math.random()}">
                </div>
            `;

            // Вставляем перед таблицей
            table.parentNode.insertBefore(searchContainer, table);

            const searchInput = searchContainer.querySelector('input');
            
            searchInput.addEventListener('input', function() {
                const searchTerm = this.value.toLowerCase();
                const rows = table.querySelectorAll('tbody tr');
                
                rows.forEach(row => {
                    const text = row.textContent.toLowerCase();
                    if (text.includes(searchTerm)) {
                        row.style.display = '';
                    } else {
                        row.style.display = 'none';
                    }
                });

                // Показываем сообщение, если ничего не найдено
                const visibleRows = Array.from(rows).filter(row => row.style.display !== 'none');
                if (visibleRows.length === 0 && searchTerm !== '') {
                    showNoResultsMessage(table);
                } else {
                    removeNoResultsMessage(table);
                }
            });
        });
    }

    // Показать сообщение "Ничего не найдено"
    function showNoResultsMessage(table) {
        if (table.querySelector('.no-results-message')) return;
        
        const message = document.createElement('tr');
        message.className = 'no-results-message';
        message.innerHTML = `
            <td colspan="100%" class="text-center py-4 text-muted">
                <i class="bi bi-search"></i> Ничего не найдено
            </td>
        `;
        table.querySelector('tbody').appendChild(message);
    }

    // Удалить сообщение "Ничего не найдено"
    function removeNoResultsMessage(table) {
        const message = table.querySelector('.no-results-message');
        if (message) {
            message.remove();
        }
    }

    // Улучшенная валидация форм
    function initFormValidation() {
        const forms = document.querySelectorAll('form');
        
        forms.forEach(form => {
            form.addEventListener('submit', function(e) {
                if (!form.checkValidity()) {
                    e.preventDefault();
                    e.stopPropagation();
                }
                
                form.classList.add('was-validated');
            }, false);

            // Валидация в реальном времени
            const inputs = form.querySelectorAll('input, textarea, select');
            inputs.forEach(input => {
                input.addEventListener('blur', function() {
                    if (input.checkValidity()) {
                        input.classList.remove('is-invalid');
                        input.classList.add('is-valid');
                    } else {
                        input.classList.remove('is-valid');
                        input.classList.add('is-invalid');
                    }
                });
            });
        });
    }

    // Подтверждение удаления с улучшенным диалогом
    function initDeleteConfirmations() {
        const deleteForms = document.querySelectorAll('form[action*="Delete"]');
        
        deleteForms.forEach(form => {
            form.addEventListener('submit', function(e) {
                e.preventDefault();
                
                // Создаем модальное окно подтверждения
                const modal = createConfirmModal();
                document.body.appendChild(modal);
                
                // Показываем модальное окно
                const bsModal = new bootstrap.Modal(modal);
                bsModal.show();
                
                // Обработка подтверждения
                modal.querySelector('.btn-confirm-delete').addEventListener('click', function() {
                    bsModal.hide();
                    setTimeout(() => {
                        form.submit();
                    }, 300);
                });
            });
        });
    }

    // Создать модальное окно подтверждения
    function createConfirmModal() {
        const modal = document.createElement('div');
        modal.className = 'modal fade';
        modal.innerHTML = `
            <div class="modal-dialog modal-dialog-centered">
                <div class="modal-content">
                    <div class="modal-header border-0">
                        <h5 class="modal-title">
                            <i class="bi bi-exclamation-triangle-fill text-warning me-2"></i>
                            Подтверждение удаления
                        </h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                    </div>
                    <div class="modal-body">
                        <p>Вы уверены, что хотите удалить эту запись? Это действие нельзя отменить.</p>
                    </div>
                    <div class="modal-footer border-0">
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Отмена</button>
                        <button type="button" class="btn btn-danger btn-confirm-delete">
                            <i class="bi bi-trash me-1"></i>Удалить
                        </button>
                    </div>
                </div>
            </div>
        `;
        return modal;
    }

    // Инициализация подсказок Bootstrap
    function initTooltips() {
        const tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'));
        tooltipTriggerList.map(function (tooltipTriggerEl) {
            return new bootstrap.Tooltip(tooltipTriggerEl);
        });
    }

    // Анимации при загрузке
    function initAnimations() {
        const elements = document.querySelectorAll('.table, .btn-lg, .card');
        elements.forEach((el, index) => {
            el.style.opacity = '0';
            el.style.transform = 'translateY(20px)';
            
            setTimeout(() => {
                el.style.transition = 'opacity 0.5s ease, transform 0.5s ease';
                el.style.opacity = '1';
                el.style.transform = 'translateY(0)';
            }, index * 50);
        });
    }

    // Улучшение работы с датами
    function initDateInputs() {
        const dateInputs = document.querySelectorAll('input[type="date"]');
        dateInputs.forEach(input => {
            // Устанавливаем максимальную дату (сегодня) для некоторых полей
            if (input.name && (input.name.includes('Date') || input.name.includes('Timestamp'))) {
                const today = new Date().toISOString().split('T')[0];
                if (!input.value) {
                    input.value = today;
                }
            }
        });
    }

    // Показ уведомлений
    window.showNotification = function(message, type = 'success') {
        const notification = document.createElement('div');
        notification.className = `alert alert-${type} alert-dismissible fade show position-fixed`;
        notification.style.cssText = 'top: 20px; right: 20px; z-index: 9999; min-width: 300px;';
        notification.innerHTML = `
            ${message}
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        `;
        
        document.body.appendChild(notification);
        
        setTimeout(() => {
            notification.remove();
        }, 5000);
    };

    // Обработка успешных операций (если есть параметры в URL)
    const urlParams = new URLSearchParams(window.location.search);
    if (urlParams.get('success') === 'true') {
        showNotification('Операция выполнена успешно!', 'success');
    }
    if (urlParams.get('error') === 'true') {
        showNotification('Произошла ошибка при выполнении операции.', 'danger');
    }

    // Улучшение таблиц: чередование строк при фильтрации
    function updateTableStripes(table) {
        const visibleRows = Array.from(table.querySelectorAll('tbody tr'))
            .filter(row => row.style.display !== 'none' && !row.classList.contains('no-results-message'));
        
        visibleRows.forEach((row, index) => {
            if (index % 2 === 0) {
                row.style.backgroundColor = '';
            } else {
                row.style.backgroundColor = '#f8f9fa';
            }
        });
    }

    // Экспорт таблицы в CSV (опционально)
    window.exportTableToCSV = function(tableId, filename) {
        const table = document.getElementById(tableId) || document.querySelector('table');
        if (!table) return;

        let csv = [];
        const rows = table.querySelectorAll('tr');

        for (let i = 0; i < rows.length; i++) {
            const row = [], cols = rows[i].querySelectorAll('td, th');

            for (let j = 0; j < cols.length - 1; j++) { // -1 чтобы исключить колонку действий
                let data = cols[j].innerText.replace(/(\r\n|\n|\r)/gm, '').replace(/"/g, '""');
                row.push('"' + data + '"');
            }

            csv.push(row.join(','));
        }

        const csvFile = new Blob([csv.join('\n')], { type: 'text/csv' });
        const downloadLink = document.createElement('a');
        downloadLink.download = filename || 'table.csv';
        downloadLink.href = window.URL.createObjectURL(csvFile);
        downloadLink.style.display = 'none';
        document.body.appendChild(downloadLink);
        downloadLink.click();
        document.body.removeChild(downloadLink);
    };

    // Автосохранение формы (опционально)
    function initAutoSave() {
        const forms = document.querySelectorAll('form[action*="Create"], form[action*="Edit"]');
        forms.forEach(form => {
            const inputs = form.querySelectorAll('input, textarea, select');
            inputs.forEach(input => {
                const key = `autosave_${form.action}_${input.name}`;
                
                // Восстанавливаем сохраненные значения
                const saved = localStorage.getItem(key);
                if (saved && !input.value) {
                    input.value = saved;
                }
                
                // Сохраняем при изменении
                input.addEventListener('input', function() {
                    localStorage.setItem(key, this.value);
                });
            });
            
            // Очищаем при успешной отправке
            form.addEventListener('submit', function() {
                inputs.forEach(input => {
                    const key = `autosave_${form.action}_${input.name}`;
                    localStorage.removeItem(key);
                });
            });
        });
    }

    // Инициализация автосохранения (можно включить по желанию)
    // initAutoSave();

})();

