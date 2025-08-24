// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGDetailLogPacket : IMessage<DGDetailLogPacket>
    {
        private static readonly MessageParser<DGDetailLogPacket> _parser = new MessageParser<DGDetailLogPacket>(() => new DGDetailLogPacket());
        
        public static MessageParser<DGDetailLogPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGDetailLogPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        public DGDetailLogPacket Clone() { return new DGDetailLogPacket(this); }

        public DGDetailLogPacket(DGDetailLogPacket other) : this()
        {
            pid_ = other.pid_;
        }

        public override bool Equals(object other) { return Equals(other as DGDetailLogPacket); }
        
        public bool Equals(DGDetailLogPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGDetailLogPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
