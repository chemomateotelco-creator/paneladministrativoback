using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.Data.SqlClient;
using PanelAdministrativo.DTOs;

namespace PanelAdministrativo.Services
{
    public class CSAccesos
    {
        private readonly string _connectionString;

        public CSAccesos(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ConexionDB");
        }

        public async Task<List<OpcionDTO>> ObtenerPermisosUsuarioAsync(int usuarioId)
        {

            var opciones = new List<OpcionDTO>();
            using var conn = new SqlConnection(_connectionString);

            // SQL con 4 JOINs para conectar Usuario con sus Opciones
            const string sql = @"
                            SELECT DISTINCT o.nombre, o.url 
                            FROM Usuarios u
                            INNER JOIN rolesusuarios ur ON u.Id = ur.idusuario
                            INNER JOIN roles r ON ur.idrol = r.id
                            INNER JOIN rolesOpciones ro ON r.id = ro.idrol
                            INNER JOIN Opciones o ON ro.Idopcion = o.Id
                            WHERE u.Id = @UsuarioId";

            var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@UsuarioId", usuarioId);

            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var dto = new OpcionDTO
                {
                    Name = reader.GetString(0),
                    Url = reader.GetString(1)
                };

                opciones.Add(dto);
            }
            return opciones;
        }



        public async Task<List<RolDTO>> ObtenerRolesAsync()
        {

            var roles = new List<RolDTO>();
            using var conn = new SqlConnection(_connectionString);

            // SQL con 4 JOINs para conectar Usuario con sus Opciones
            const string sql = @"
                            SELECT r.id, r.nombre, r.descripcion 
                            FROM Roles r";
                            

            var cmd = new SqlCommand(sql, conn);
            await conn.OpenAsync();
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var dto = new RolDTO
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Descripcion = reader.GetString(2)
                };

                roles.Add(dto);
            }
            return roles;
        }

    }
}
