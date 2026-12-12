# Pregunta de diseño

Opcion A (distancia al personaje): es la mas facil de hacer, pero si el jugador camina a la misma velocidad que el enemigo nunca se pasa de la distancia X y se lo puede llevar por todo el mapa.

Opcion B (distancia al segmento entre A y B): el enemigo tiene un territorio fijo alrededor de su ruta. Para saber la distancia se proyecta la posicion del enemigo sobre el segmento con el producto punto, se limita entre 0 y 1 y asi se obtiene el punto mas cercano. Si el enemigo esta mas lejos que X de ese punto deja de perseguir.

Opcion C (distancia a la ultima posicion de patrulla): hay que guardar la posicion justo cuando deja de patrullar y empieza a perseguir. Es facil, pero el territorio cambia dependiendo de donde vio al jugador, por ejemplo si lo ve en el punto A puede irse X unidades mas alla de A.

Yo escogi la opcion B porque asi el enemigo siempre se queda cerca de su zona sin importar la velocidad del jugador ni donde lo haya visto. Cuando abandona la persecucion regresa al punto mas cercano del segmento y luego sigue patrullando. Mientras regresa no revisa si ve al jugador para que no se quede cambiando de estado.

En el script deje las tres opciones para escoger en el Inspector y la distancia X tambien se puede cambiar.
