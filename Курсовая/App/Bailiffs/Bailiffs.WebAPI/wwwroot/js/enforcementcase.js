let enforcementCaseModal;
let enforcementCaseForm;

$(document).ready(function() {
    loadEnforcementCases();
    loadDebtors();
    loadBailiffs();

    enforcementCaseModal = new bootstrap.Modal(document.getElementById('enforcementCaseModal'));
    enforcementCaseForm = document.getElementById('enforcementCaseForm');

    $('#addBtn').click(function() {
        openEnforcementCaseModal();
    });

    $('#enforcementCaseForm').on('submit', function(e) {
        e.preventDefault();
        saveEnforcementCase();
    });

    $('#enforcementCaseTable').on('click', '.btn-delete', function() {
        const id = $(this).data('id');
        if (confirm('Удалить запись?')) {
            deleteEnforcementCase(id);
        }
    });
    
    $('#enforcementCaseTable').on('click', '.btn-edit', function() {
        const id = $(this).data('id');
        editEnforcementCase(id);
    });
});

function loadDebtors() {
    fetch('/api/debtor')
        .then(r => r.json())
        .then(data => {
            const select = $('#debtorId');
            select.empty();
            select.append('<option value="">Выберите должника</option>');
            data.forEach(d => {
                select.append(`<option value="${d.id}">${d.fullName}</option>`);
            });
        });
}

function loadBailiffs() {
    fetch('/api/bailiff')
        .then(r => r.json())
        .then(data => {
            const select = $('#bailiffId');
            select.empty();
            select.append('<option value="">Выберите судебного пристава</option>');
            data.forEach(b => {
                select.append(`<option value="${b.id}">${b.name}</option>`);
            });
        });
}

function loadEnforcementCases() {
    fetch('/api/enforcementcase')
        .then(r => r.json())
        .then(data => {
            const tbody = $('#enforcementCaseTable tbody');
            tbody.empty();
            if (data.length === 0) {
                tbody.append('<tr><td colspan="8" class="text-center empty-state"><i class="bi bi-inbox"></i><br>Нет данных</td></tr>');
                return;
            }
            data.forEach(ec => {
                tbody.append(`<tr>
<td>${ec.id}</td>
<td>${ec.caseNumber}</td>
<td>${ec.debtor}</td>
<td>${ec.bailiff}</td>
<td>${ec.caseDate}</td>
<td>${ec.debtAmount.toLocaleString('ru-RU')} ₽</td>
<td><span class="badge bg-info">${ec.status || 'в работе'}</span></td>
<td>
  <div class="d-flex gap-2 flex-nowrap justify-content-center">
    <button class="btn btn-light border btn-square btn-edit" title="Редактировать" data-id="${ec.id}"><i class="bi bi-pencil"></i></button>
    <button class="btn btn-danger btn-square btn-delete" title="Удалить" data-id="${ec.id}"><i class="bi bi-trash"></i></button>
  </div>
</td>
</tr>`);
            });
        })
        .catch(err => {
            console.error('Error loading enforcement cases:', err);
            showNotification('Ошибка загрузки данных', 'danger');
        });
}

function deleteEnforcementCase(id) {
    fetch('/api/enforcementcase/' + id, {
        method: 'DELETE'
    })
    .then(async r => {
        if (r.ok) {
            loadEnforcementCases();
            showNotification('Исполнительное производство успешно удалено!', 'success');
        } else {
            const data = await r.json();
            showNotification(data.message || 'Ошибка удаления', 'danger');
        }
    })
    .catch(err => {
        console.error('Error deleting enforcement case:', err);
        showNotification('Произошла ошибка при удалении', 'danger');
    });
}

function openEnforcementCaseModal() {
    $('#enforcementCaseModalTitle').html('<i class="bi bi-folder-check me-2"></i>Добавить исполнительное производство');
    enforcementCaseForm.reset();
    $('#enforcementCaseId').val('');
    $('#status').val('в работе');
    enforcementCaseModal.show();
}

function editEnforcementCase(id) {
    fetch('/api/enforcementcase/' + id + '/edit')
        .then(r => {
            if (!r.ok) throw new Error('Ошибка загрузки данных');
            return r.json();
        })
        .then(data => {
            $('#enforcementCaseModalTitle').html('<i class="bi bi-folder-check me-2"></i>Редактировать исполнительное производство');
            $('#enforcementCaseId').val(data.id);
            $('#debtorId').val(data.debtorId);
            $('#bailiffId').val(data.bailiffId);
            $('#caseNumber').val(data.caseNumber);
            $('#caseDate').val(data.caseDate);
            $('#debtAmount').val(data.debtAmount);
            $('#status').val(data.status || 'в работе');
            enforcementCaseModal.show();
        })
        .catch(err => {
            console.error('Error loading enforcement case:', err);
            showNotification('Ошибка загрузки данных', 'danger');
        });
}

function saveEnforcementCase() {
    const formData = {
        debtorId: parseInt($('#debtorId').val()),
        bailiffId: parseInt($('#bailiffId').val()),
        caseNumber: $('#caseNumber').val(),
        caseDate: $('#caseDate').val(),
        debtAmount: parseFloat($('#debtAmount').val()),
        status: $('#status').val() || null
    };

    const id = $('#enforcementCaseId').val();
    const url = id ? `/api/enforcementcase/${id}` : '/api/enforcementcase';
    const method = id ? 'PUT' : 'POST';

    fetch(url, {
        method: method,
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(formData)
    })
    .then(async r => {
        const data = await r.json();
        if (r.ok) {
            enforcementCaseModal.hide();
            loadEnforcementCases();
            showNotification('Исполнительное производство успешно сохранено!', 'success');
        } else {
            handleErrors(data);
        }
    })
    .catch(err => {
        console.error('Error saving enforcement case:', err);
        showNotification('Произошла ошибка при сохранении', 'danger');
    });
}

function handleErrors(errorData) {
    $('.is-invalid').removeClass('is-invalid');
    $('.field-error').remove();
    
    if (errorData.message) {
        showNotification(errorData.message, 'danger');
        return;
    }
    
    if (errorData.errors) {
        let hasErrors = false;
        Object.keys(errorData.errors).forEach(field => {
            const fieldName = field.charAt(0).toLowerCase() + field.slice(1);
            const input = $(`#${fieldName}`).length ? $(`#${fieldName}`) : $(`[name="${fieldName}"]`);
            
            if (input.length) {
                hasErrors = true;
                input.addClass('is-invalid');
                const errorMessages = errorData.errors[field];
                
                let errorText = '';
                if (Array.isArray(errorMessages)) {
                    errorText = errorMessages[0];
                } else if (typeof errorMessages === 'object' && errorMessages.Errors) {
                    errorText = Array.isArray(errorMessages.Errors) ? errorMessages.Errors[0] : errorMessages.Errors;
                } else if (typeof errorMessages === 'string') {
                    errorText = errorMessages;
                }
                
                if (errorText) {
                    input.after(`<div class="field-error text-danger small mt-1">${errorText}</div>`);
                }
            }
        });
        
        if (hasErrors) {
            showNotification('Пожалуйста, исправьте ошибки в форме', 'danger');
        }
    }
}

function showNotification(message, type) {
    const notification = $('<div>')
        .addClass(`alert alert-${type} alert-dismissible fade show position-fixed`)
        .css({ top: '20px', right: '20px', 'z-index': '9999', 'min-width': '300px' })
        .html(`${message}<button type="button" class="btn-close" data-bs-dismiss="alert"></button>`);
    
    $('body').append(notification);
    
    setTimeout(() => {
        notification.alert('close');
    }, 5000);
}

