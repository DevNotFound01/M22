// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class CGPlayerCreatePacket : IMessage<CGPlayerCreatePacket>
    {
        private static readonly MessageParser<CGPlayerCreatePacket> _parser = new MessageParser<CGPlayerCreatePacket>(() => new CGPlayerCreatePacket());
        
        public static MessageParser<CGPlayerCreatePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public CGPlayerCreatePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint index_;
        public uint Index
        {
            get { return index_; }
            set { index_ = value; }
        }

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
        }

        private uint job_;
        public uint Job
        {
            get { return job_; }
            set { job_ = value; }
        }

        private uint shape_;
        public uint Shape
        {
            get { return shape_; }
            set { shape_ = value; }
        }

        private uint con_;
        public uint Con
        {
            get { return con_; }
            set { con_ = value; }
        }

        private uint int_;
        public uint Int
        {
            get { return int_; }
            set { int_ = value; }
        }

        private uint str_;
        public uint Str
        {
            get { return str_; }
            set { str_ = value; }
        }

        private uint dex_;
        public uint Dex
        {
            get { return dex_; }
            set { dex_ = value; }
        }

        public CGPlayerCreatePacket Clone() { return new CGPlayerCreatePacket(this); }

        public CGPlayerCreatePacket(CGPlayerCreatePacket other) : this()
        {
            index_ = other.index_;
            name_ = other.name_;
            job_ = other.job_;
            shape_ = other.shape_;
            con_ = other.con_;
            int_ = other.int_;
            str_ = other.str_;
            dex_ = other.dex_;
        }

        public override bool Equals(object other) { return Equals(other as CGPlayerCreatePacket); }
        
        public bool Equals(CGPlayerCreatePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(CGPlayerCreatePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
