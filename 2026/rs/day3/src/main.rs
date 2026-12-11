use std::{cmp, fs};

fn count_squares(positions: &Vec<Vec<bool>>, (y, x): (usize, usize)) -> i32 {
    if !positions[y][x] {
        return 0;
    }

    let mut count = 0;

    for i in 1..cmp::min(positions.len() - y, positions[y].len() - x) {
        if positions[y + i][x]
            && positions[y][x + i]
            && positions[y + i][x + i]
        {
            count += 1;
        }
    }

    return count;
}

fn count_rotated_squares(positions: &Vec<Vec<bool>>, (y, x): (usize, usize)) -> i32 {
    if !positions[y][x] {
        return 0;
    }

    let mut count = 0;

    for diff_y in 1..positions.len() - y {
        for diff_x in 0..positions[0].len() - x {

            let (corner_y, corner_x) = ((y + diff_y) as i32, (x + diff_x) as i32);
            if corner_y < 0 || corner_x < 0 || corner_y >= positions.len() as i32 || corner_x >= positions[0].len() as i32 {
                continue;
            }
            if !positions[corner_y as usize][corner_x as usize] {
                continue;
            }

            let (corner_y, corner_x) = ((corner_y - diff_x as i32), (corner_x + diff_y as i32));
            if corner_y < 0 || corner_x < 0 || corner_y >= positions.len() as i32 || corner_x >= positions[0].len() as i32 {
                continue;
            }
            if !positions[corner_y as usize][corner_x as usize] {
                continue;
            }

            let (corner_y, corner_x) = (corner_y - diff_y as i32, corner_x - diff_x as i32);
            if corner_y < 0 || corner_x < 0 || corner_y >= positions.len() as i32 || corner_x >= positions[0].len() as i32 {
                continue;
            }
            if !positions[corner_y as usize][corner_x as usize] {
                continue;
            }

            count += 1;
        }
    }

    return count;
}

fn main() {
    let positions = fs::read_to_string("input.txt").unwrap().trim().lines()
        .map(|line| line.chars().map(|c| c == '#').collect::<Vec<bool>>())
        .collect::<Vec<Vec<bool>>>();

    let mut total_count = 0;
    let mut rotated_count = 0;

    for y in 0..positions.len() {
        for x in 0..positions[y].len() {
            total_count += count_squares(&positions, (y, x));
            rotated_count += count_rotated_squares(&positions, (y, x));
        }
    }

    println!("Total count: {}", total_count);
    println!("Rotated count: {}", rotated_count);
}
