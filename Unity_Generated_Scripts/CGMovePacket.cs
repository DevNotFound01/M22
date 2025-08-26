// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGMovePacket : IMessage<CGMovePacket>
    {
        private static readonly MessageParser<CGMovePacket> _parser = new MessageParser<CGMovePacket>(() => new CGMovePacket());
        
        public static MessageParser<CGMovePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGMovePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint func_;
        public uint Func
        {
            get { return func_; }
            set { func_ = value; }
        }

        private uint arg_;
        public uint Arg
        {
            get { return arg_; }
            set { arg_ = value; }
        }

        private uint rot_;
        public uint Rot
        {
            get { return rot_; }
            set { rot_ = value; }
        }

        private uint x_;
        public uint X
        {
            get { return x_; }
            set { x_ = value; }
        }

        private uint y_;
        public uint Y
        {
            get { return y_; }
            set { y_ = value; }
        }

        private uint time_;
        public uint Time
        {
            get { return time_; }
            set { time_ = value; }
        }

        public CGMovePacket Clone() { return new CGMovePacket(this); }

        public CGMovePacket(CGMovePacket other) : this()
        {
            func_ = other.func_;
            arg_ = other.arg_;
            rot_ = other.rot_;
            x_ = other.x_;
            y_ = other.y_;
            time_ = other.time_;
        }

        public override bool Equals(object other) { return Equals(other as CGMovePacket); }
        
        public bool Equals(CGMovePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGMovePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
