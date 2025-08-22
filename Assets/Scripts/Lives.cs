using System.Collections;
using System.Collections.Generic;
using UnityEngine;

class Lives {
  private static int lives = 3;
  public static int get(){
    return lives;
  }
  public static void set(int i){
    lives = i;
  }
}