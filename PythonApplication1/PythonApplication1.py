import math





def ejer4():

  num = float (input("Ingrese un numero decimal:"))



  print("raiz2: ",math.sqrt(num))
  print("redondeaado: ", round(num))
  print("al cubo: ", math.pow(num,3))
  print("raiz3:", math.pow(num,1/3))

  def ejer5():

    num = input("Ingrese un número:")

    dec = float(num)
    entero = round(dec)

    print("resto: ", entero%2)
    print("divi 3: ", dec/3)



  ejer5()