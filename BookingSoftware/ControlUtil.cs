// Evan Bay
// 011894105
// <copyright file="ControlUtil.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace BookingSoftware
{
    /// <summary>
    /// Defines utility functions for manipulating UI controls.
    /// </summary>
    internal static class ControlUtil
    {
        /// <summary>
        /// Centers control horizontally within parent.
        /// </summary>
        /// <param name="control">Control to be centered.</param>
        public static void CenterElementHorizontally(Control control)
        {
            if (control.Parent != null)
            {
                control.Left = (control.Parent.ClientSize.Width - control.Width) / 2;
            }
        }
    }
}
