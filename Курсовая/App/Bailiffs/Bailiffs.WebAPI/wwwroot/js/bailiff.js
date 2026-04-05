let bailiffModal;
let bailiffForm;

$(document).ready(function() {
    loadBailiffs();

    bailiffModal = new bootstrap.Modal(document.getElementById('bailiffModal'));
    bailiffForm = document.getElementById('bailiffForm');

    $('#addBtn').click(function() {
        openBailiffModal();
    });

    $('#bailiffForm').on('submit', function(e) {
        e.preventDefault();
        saveBailiff();
    });

    $('#bailiffTable').on('click', '.btn-delete', function() {
        const id = $(this).data('id');
        if (confirm('Удалить запись?')) {
            deleteBailiff(id);
        }
    });
    
    $('#bailiffTable').on('click', '.btn-edit', function() {
        const id = $(this).data('id');
        editBailiff(id);
    });
});

function loadBailiffs() {
    fetch('/api/bailiff')
        .then(r => r.json())
        .then(data => {
            const tbody = $('#bailiffTable tbody');
            tbody.empty();
            if (data.length === 0) {
                tbody.append('<tr><td colspan="6" class="text-center empty-state"><i class="bi bi-inbox"></i><br>Нет данных</td></tr>');
                return;
            }
            data.forEach(b => {
                tbody.append(`<tr>
<td>${b.id}</td>
<td>${b.name}</td>
<td>${b.rank || '-'}</td>
<td>${b.department || '-'}</td>
<td><span class="badge ${b.isActive ? 'bg-success' : 'bg-secondary'}">${b.isActive ? 'Да' : 'Нет'}</span></td>
<td>
  <div class="d-flex gap-2 flex-nowrap justify-content-center">
    <button class="btn btn-light border btn-square btn-edit" title="Редактировать" data-id="${b.id}"><i class="bi bi-pencil"></i></button>
    <button class="btn btn-danger btn-square btn-delete" title="Удалить" data-id="${b.id}"><i class="bi bi-trash"></i></button>
  </div>
</td>
</tr>`);
            });
        })
        .catch(err => {
            console.error('Error loading bailiffs:', err);
            showNotification('Ошибка загрузки данных', 'danger');
        });
}

function deleteBailiff(id) {
    fetch('/api/bailiff/' + id, {
        method: 'DELETE'
    })
    .then(async r => {
        if (r.ok) {
            loadBailiffs();
            showNotification('Судебный пристав успешно удален!', 'success');
        } else {
            const data = await r.json();
            showNotification(data.message || 'Ошибка удаления', 'danger');
        }
    })
    .catch(err => {
        console.error('Error deleting bailiff:', err);
        showNotification('Произошла ошибка при удалении', 'danger');
    });
}

function openBailiffModal() {
    $('#bailiffModalTitle').html('<i class="bi bi-person-badge me-2"></i>Добавить судебного пристава');
    bailiffForm.reset();
    $('#bailiffId').val('');
    $('#isActive').prop('checked', true);
    bailiffModal.show();
}

function editBailiff(id) {
    fetch('/api/bailiff/' + id + '/edit')
        .then(r => {
            if (!r.ok) throw new Error('Ошибка загрузки данных');
            return r.json();
        })
        .then(data => {
            $('#bailiffModalTitle').html('<i class="bi bi-person-badge me-2"></i>Редактировать судебного пристава');
            $('#bailiffId').val(data.id);
            $('#name').val(data.name);
            $('#rank').val(data.rank || '');
            $('#department').val(data.department || '');
            $('#isActive').prop('checked', data.isActive !== false);
            bailiffModal.show();
        })
        .catch(err => {
            console.error('Error loading bailiff:', err);
            showNotification('Ошибка загрузки данных', 'danger');
        });
}

function saveBailiff() {
    const formData = {
        name: $('#name').val(),
        rank: $('#rank').val() || null,
        department: $('#department').val() || null,
        isActive: $('#isActive').is(':checked')
    };

    const id = $('#bailiffId').val();
    const url = id ? `/api/bailiff/${id}` : '/api/bailiff';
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
            bailiffModal.hide();
            loadBailiffs();
            showNotification('Судебный пристав успешно сохранен!', 'success');
        } else {
            handleErrors(data);
        }
    })
    .catch(err => {
        console.error('Error saving bailiff:', err);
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

