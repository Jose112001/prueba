function FnGuardar() {

    let Usuario = {
        NumeroDocumento: parseInt($("#inputcc").val()),
        Nombre: $("#inputNombre").val()
    };


    $.ajax({
        type: "POST",
        url: F_GuardarUsuario,
        dataType: "json",
        data: Usuario,
        success: function (response) {
            alert(response.mensaje);

            if (response.success) {
                $("#inputcc").val("");
                $("#inputNombre").val("");
            }
        },
        error: function (error) {
            console.error("Error al insertar:", error);
        }
    });
}
function FnConsultar() {

    let cc = $("#inputcc").val();

    if (!cc) {
        alert("Debe ingresar número de documento");
        return;
    }

    $.ajax({
        type: "GET",
        url: F_ConsultarUsuario,
        dataType: "json",
        data: { numeroDocumento: parseInt(cc) },

        success: function (response) {

            if (response.success) {
                $("#inputNombre").val(response.data.Nombre);
                alert("Usuario encontrado");
            } else {
                alert(response.message);
                $("#inputNombre").val("");
            }
        },
        error: function (error) {
            console.error("Error al consultar:", error);
        }
    });
}
function FnEliminar() {

    let cc = $("#inputcc").val();

    if (!cc) {
        alert("Debe ingresar número de documento");
        return;
    }

    if (!confirm("¿Seguro que desea eliminar el usuario?"))
        return;

    $.ajax({
        type: "POST",
        url: F_EliminarUsuario,
        dataType: "json",
        data: { numeroDocumento: parseInt(cc) },

        success: function (response) {

            alert(response.mensaje);

            if (response.success) {
                $("#inputcc").val("");
                $("#inputNombre").val("");
            }
        },
        error: function (error) {
            console.error("Error al eliminar:", error);
        }
    });
}
