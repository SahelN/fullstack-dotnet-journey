# Flexbox Garage

A parking garage page built with HTML and CSS Flexbox.

![Garage with four parking spots per row](images/garage-4-per-row.png)

## What it does

- The garage is centered and has a max width of 800px
- Parking spots are placed in rows with an even gap between them
- Spots wrap to a new row when there is no more space
- Each car is centered inside its parking spot

## Responsive layout

The spots wrap by themselves with `flex-wrap`, without any media queries.

**Medium window: three per row**

![Garage with three parking spots per row](images/garage-3-per-row.png)

**Small window: two per row**

<img src="images/garage-2-per-row.png" alt="Garage with two parking spots per row" width="400">

## What I practiced

- `display: flex`, `flex-wrap` and `gap`
- `justify-content` and `align-items`
- `max-width` and `box-sizing: border-box`

## How to run

Open `index.html` in a browser.
