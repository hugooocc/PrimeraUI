using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Note
{
    public string Title;
    public string Text;
}

public class NotesAppController : MonoBehaviour
{
    // Variables de la UI
    private UIDocument _uiDocument;
    private TextField _nameField;
    private TextField _noteField;
    private Button _addButton;
    private Button _clearButton;
    
    private VisualElement _notesListContainer; 
    
    private Label _detailTitleLabel;
    private Label _detailTextLabel;

    private List<Note> _notes = new List<Note>();

    private void OnEnable()
    {
        _uiDocument = GetComponent<UIDocument>();
        var root = _uiDocument.rootVisualElement;

        if (root == null)
        {
            Debug.LogError("No se ha encontrado el root visual element.");
            return;
        }

        // Búsqueda de elementos
        _nameField = root.Q<TextField>("nameField");
        _noteField = root.Q<TextField>("noteField");
        _addButton = root.Q<Button>("addButton");
        _notesListContainer = root.Q<VisualElement>("noteListContainer"); 
        _detailTitleLabel = root.Q<Label>("detailTitleLabel");
        _detailTextLabel = root.Q<Label>("detailTextLabel");
        _clearButton = root.Q<Button>("clearButton");

        // Diagnóstico del botón
        if (_clearButton == null)
        {
            Debug.LogError("❌ ERROR: No encuentro el botón 'clearButton'.");
        }
        else
        {
            Debug.Log("✅ Botón 'clearButton' conectado.");
            _clearButton.clicked += OnClearClicked;
        }

        if (_addButton != null)
            _addButton.clicked += OnAddNoteClicked;
    }

    private void OnAddNoteClicked()
    {
        // 1. Validar
        if (_nameField == null || string.IsNullOrEmpty(_nameField.value)) return;

        // 2. Crear datos
        var newNote = new Note
        {
            Title = _nameField.value,
            Text = _noteField.value
        };
        _notes.Add(newNote);

        // 3. Crear botón visual
        var noteButton = new Button();
        noteButton.text = newNote.Title;
        noteButton.AddToClassList("noteItem"); 
        noteButton.userData = newNote;

        noteButton.clicked += () =>
        {
            var n = (Note)noteButton.userData;
            ShowNoteDetail(n);
        };

        // 4. Añadir a la lista visual
        if (_notesListContainer != null)
        {
            _notesListContainer.Add(noteButton);
        }

        // 5. LIMPIEZA SUAVE (Solo texto)
        // Aquí es donde cambiamos: NO llamamos a borrar todo, solo el texto
        _nameField.value = "";
        _noteField.value = "";
    }

    private void ShowNoteDetail(Note note)
    {
        if (_detailTitleLabel != null) _detailTitleLabel.text = note.Title;
        if (_detailTextLabel != null) _detailTextLabel.text = note.Text;
    }

    private void OnClearClicked()
    {
        Debug.Log("🧹 BORRADO TOTAL (Reset de la app)..."); 

        // 1. Borrar cajas de texto
        if (_nameField != null) _nameField.value = "";
        if (_noteField != null) _noteField.value = "";
        
        // 2. Borrar botones de la lista visual
        if (_notesListContainer != null) 
        {
            _notesListContainer.Clear(); 
        }

        // 3. Borrar datos de la memoria
        _notes.Clear(); 

        // 4. Resetear panel derecho
        if (_detailTitleLabel != null) _detailTitleLabel.text = "Selecciona una nota";
        if (_detailTextLabel != null) _detailTextLabel.text = "...";
    }
}