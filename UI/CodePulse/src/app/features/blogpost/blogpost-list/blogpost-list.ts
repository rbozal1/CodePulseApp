import { Component, inject } from '@angular/core';
import { RouterLink } from "@angular/router";
import { BlogPostService } from '../services/blog-post-service';

@Component({
  selector: 'app-blogpost-list',
  imports: [RouterLink],
  templateUrl: './blogpost-list.html',
  styleUrl: './blogpost-list.css',
})
export class BlogpostList {
[x: string]: any;

  blogPostService = inject(BlogPostService);

  getAllBlogPostRef = this.blogPostService.getAllBlogPosts();

  isLoading = this.getAllBlogPostRef.isLoading;

  error = this.getAllBlogPostRef.error;
  response = this.getAllBlogPostRef.value;
  statusCode = this.getAllBlogPostRef.statusCode;
}
