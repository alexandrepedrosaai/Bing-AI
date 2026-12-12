export interface Layer03Options { visible: boolean; opacity: number; }
export class Layer03 {
  public constructor(public readonly gl: WebGL2RenderingContext, public options: Layer03Options) {}
  public render(): void { if (!this.options.visible) return; this.gl.enable(this.gl.DEPTH_TEST); }
}
